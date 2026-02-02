using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.Inventory.MaterialIssues;
using mogaHMS.Domain.Contracts.Inventory.ReceiptPermissions;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.InventoryModule
{
    public class MaterialIssuePermissionService(
        IUnitOfWork unitOfWork,
        IDailyRestrictionService dailyRestrictionService,
        IInventoryMonitoringService inventoryMonitoringService,
        IReceiptPermissionService receiptPermissionService,
        ILogger<MaterialIssuePermissionService> logger ,
        ISettingsService settingsService
        ) : IMaterialIssuePermissionService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
        private readonly IInventoryMonitoringService _inventoryMonitoringService = inventoryMonitoringService;
        private readonly IReceiptPermissionService _receiptPermissionService = receiptPermissionService;
        private readonly ILogger<MaterialIssuePermissionService> _logger = logger;
        private readonly ISettingsService _settingsService = settingsService;

        public async Task<ApiResponse<MaterialIssuePermissionToReturnResponse>> CreateAsync( MaterialIssuePermissionRequest request, DailyRestriction? dailyRestrictionRequest,CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // ================== 1) Validate Type ==================
                if (!Enum.TryParse<MaterialIssueType>(request.Type, true, out var issueType))
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>
                        .Failure(AppErrors.InvalidType, new());

                // ================== 2) Store ==================
                var store = await _unitOfWork.Repository<Store>()
                    .GetByIdAsync(request.StoreId, cancellationToken);

                if (store == null)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>
                        .Failure(AppErrors.NotFound, new());

                // ================== 3) Resolve Target ==================
                var (targetId, targetName, targetAccountId) =
                    await ResolveTargetAsync(issueType, request.StoreId, request.TargetId, cancellationToken);

                if (issueType != MaterialIssueType.Waste && !targetAccountId.HasValue)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>
                        .Failure(new ErrorModel("الحساب المحاسبي للجهة المستهدفة غير موجود", AppStatusCode.Failed), new());

                // ================== 4) Validate Items ==================
                foreach (var reqItem in request.Items)
                {
                    var item = await _unitOfWork.Repository<Item>()
                        .GetByIdAsync(reqItem.ItemId, cancellationToken);

                    if (item == null)
                        return ApiResponse<MaterialIssuePermissionToReturnResponse>
                            .Failure(new ErrorModel($"الصنف رقم {reqItem.ItemId} غير موجود", AppStatusCode.NotFound), new());

                    if (reqItem.Quantity > item.CurrentBalance)
                        return ApiResponse<MaterialIssuePermissionToReturnResponse>
                            .Failure(new ErrorModel(
                                $"الكمية المطلوبة ({reqItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي ({item.CurrentBalance})",
                                AppStatusCode.Failed), new());
                }

                // ================== 5) Create Permission ==================
                var permission = new MaterialIssuePermission
                {
                    PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                    PermissionDate = request.PermissionDate ?? DateTime.UtcNow,
                    Notes = request.Notes,
                    StoreId = request.StoreId,
                    Type = issueType,
                    TargetId = targetId,
                    DisbursementRequestId = request.DisbursementRequestId,
                    IsAutoIssue = true
                };

                await _unitOfWork.Repository<MaterialIssuePermission>()
                    .AddAsync(permission, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                // ================== 6) Issue Items (FIFO / FEFO) ==================
                foreach (var reqItem in request.Items)
                {
                    var item = await _unitOfWork.Repository<Item>()
                        .GetByIdAsync(reqItem.ItemId, cancellationToken);

                    decimal qtyToIssue = reqItem.Quantity;
                    decimal totalIssueCost = 0m;

                    var issueItem = new MaterialIssueItem
                    {
                        MaterialIssuePermissionId = permission.Id,
                        ItemId = reqItem.ItemId,
                        Quantity = reqItem.Quantity,
                        Unit = reqItem.Unit
                    };

                    await _unitOfWork.Repository<MaterialIssueItem>()
                        .AddAsync(issueItem, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                    var batches = await _unitOfWork.Repository<ItemBatch>()
                        .Query(b =>
                            b.ItemId == item!.Id &&
                            b.StoreId == request.StoreId &&
                            b.RemainingQuantity > 0)
                        .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue) // FEFO
                        .ThenBy(b => b.Id)
                        .ToListAsync(cancellationToken);

                    foreach (var batch in batches)
                    {
                        if (qtyToIssue <= 0) break;

                        var takeQty = Math.Min(qtyToIssue, batch.RemainingQuantity);

                        batch.RemainingQuantity -= takeQty;
                        qtyToIssue -= takeQty;
                        totalIssueCost += takeQty * batch.UnitCost;

                        await _unitOfWork.Repository<MaterialIssueBatch>()
                            .AddAsync(new MaterialIssueBatch
                            {
                                MaterialIssueItemId = issueItem.Id,
                                ItemBatchId = batch.Id,
                                BatchNumber = batch.BatchNumber,
                                Quantity = takeQty,
                                UnitCost = batch.UnitCost
                            }, cancellationToken);

                        _unitOfWork.Repository<ItemBatch>().Update(batch);
                    }

                    if (qtyToIssue > 0)
                        return ApiResponse<MaterialIssuePermissionToReturnResponse>
                            .Failure(new ErrorModel($"لا توجد كمية كافية للصنف '{item!.Name}'", AppStatusCode.Failed), new());

                    issueItem.UnitPrice = totalIssueCost / issueItem.Quantity;
                    issueItem.TotalPrice = totalIssueCost;

                    item!.CurrentBalance -= (long)issueItem.Quantity;
                    _unitOfWork.Repository<Item>().Update(item);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                // ================== 7) Accounting ==================
                var totalAmount = permission.Items.Sum(i => i.TotalPrice);
                if (issueType == MaterialIssueType.DoctorTransfer && request.TargetId.HasValue)
                {
                    await _unitOfWork.Repository<DoctorFinancialTransaction>()
                        .AddAsync(new DoctorFinancialTransaction
                        {
                            DoctorId = request.TargetId.Value,
                            Date = permission.PermissionDate ?? DateTime.UtcNow,
                            Type = DoctorTransactionType.MaterialExpense,
                            Amount = totalAmount,
                            ReferenceId = permission.Id,
                            Notes = $"صرف مواد (إذن رقم {permission.PermissionNumber})"
                        }, cancellationToken);
                }

                var dailyRestriction = dailyRestrictionRequest ?? new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = permission.PermissionDate,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Stores,
                    Description = $"قيد إذن صرف مواد رقم {permission.PermissionNumber} - {issueType.GetArabicValue()}",
                    Details = new List<DailyRestrictionDetail>
                    {
                        new()
                        {
                            AccountId = targetAccountId,
                            Debit = totalAmount,
                            Credit = 0,
                            From = store.Name,
                            To = targetName
                        },
                        new()
                        {
                            AccountId = store.AccountId,
                            Debit = 0,
                            Credit = totalAmount,
                            From = targetName,
                            To = store.Name
                        }
                    }
                        };

                await _unitOfWork.Repository<DailyRestriction>()
                    .AddAsync(dailyRestriction, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                permission.DailyRestrictionId = dailyRestriction.Id;
                _unitOfWork.Repository<MaterialIssuePermission>().Update(permission);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                // ================== 8) Response ==================
                return ApiResponse<MaterialIssuePermissionToReturnResponse>.Success(
                    AppErrors.AddSuccess,
                    new MaterialIssuePermissionToReturnResponse
                    {
                        Id = permission.Id,
                        Number = permission.PermissionNumber,
                        StoreName = store.Name,
                        TargetName = targetName,
                        DailyRestriction = new PartialDailyRestrictionResponse
                        {
                            Id = dailyRestriction.Id,
                            Amount = totalAmount,
                            From = store.Name,
                            To = targetName,
                            RestrictionDate = dailyRestriction.RestrictionDate,
                            RestrictionNumber = dailyRestriction.RestrictionNumber,
                            Number = permission.PermissionNumber
                        }
                    });
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error creating material issue permission");
                return ApiResponse<MaterialIssuePermissionToReturnResponse>
                    .Failure(AppErrors.TransactionFailed, new());
            }
        }

        public async Task<ApiResponse<PagedResponse<MaterialIssuePermissionResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            var spec = new MaterialIssuePermissionSpecification(request);

            var issuePermissions = await _unitOfWork.Repository<MaterialIssuePermission>()
                .ListAsync(spec, cancellationToken);

            var totalSpec = new MaterialIssuePermissionSpecification(request);
            totalSpec.DisablePagination();

            var totalCount = await _unitOfWork.Repository<MaterialIssuePermission>()
                .CountBySpecAsync(totalSpec, cancellationToken);

            var data = new List<MaterialIssuePermissionResponse>();

            foreach (var x in issuePermissions)
            {
                var (targetId, targetName, targetAccountId) = await ResolveTargetAsync(x.Type, x.StoreId, x.TargetId, cancellationToken);


                data.Add(new MaterialIssuePermissionResponse
                {
                    Id = x.Id,
                    PermissionNumber = x.PermissionNumber,
                    DocumentNumber = x.DocumentNumber,
                    PermissionDate = x.PermissionDate,
                    StoreId = x.StoreId,
                    StoreName = x.Store.Name,
                    Notes = x.Notes,
                    Type = x.Type.ToString(),
                    TargetId = x.TargetId,
                    TargetName = targetName,
                    IsDeleted = x.IsDeleted,
                    IsAutoIssue = x.IsAutoIssue,
                    Items = x.Items.Select(i => new MaterialIssueItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item.Name,
                        Unit = i.Unit,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        TotalPrice = i.TotalPrice
                    }).ToList(),

                    DisbursementRequestId = x.DisbursementRequestId,
                    DisbursementRequestNumber = x.DisbursementRequest?.Number ?? "",
                });
            }

            var pagedResponse = new PagedResponse<MaterialIssuePermissionResponse>(data, totalCount, request.PageNumber, request.PageSize);

            return ApiResponse<PagedResponse<MaterialIssuePermissionResponse>>.Success(AppErrors.Success, pagedResponse);
        }

        public async Task<ApiResponse<MaterialIssuePermissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var spec = new MaterialIssuePermissionSpecification(id);

            var permission = await _unitOfWork.Repository<MaterialIssuePermission>()
                .GetEntityWithSpecAsync(spec, cancellationToken);

            if (permission == null)
                return ApiResponse<MaterialIssuePermissionResponse>.Failure(AppErrors.NotFound, null);

            var (targetId, targetName, targetAccountId) = await ResolveTargetAsync(permission.Type, permission.StoreId, permission.TargetId, cancellationToken);

            decimal totalAmount = permission.Items?.Sum(i => i.TotalPrice) ?? 0;

            var response = new MaterialIssuePermissionResponse
            {
                Id = permission.Id,
                PermissionNumber = permission.PermissionNumber,
                DocumentNumber = permission.DocumentNumber,
                PermissionDate = permission.PermissionDate,
                StoreId = permission.StoreId,
                StoreName = permission.Store?.Name ?? "",
                Type = permission.Type.ToString() ?? null,
                TargetId = permission.TargetId,
                TargetName = targetName,
                Notes = permission.Notes ?? "",
                IsAutoIssue = permission.IsAutoIssue,
                Items = permission.Items?.Select(i => new MaterialIssueItemResponse
                {
                    ItemId = i.ItemId,
                    ItemName = i.Item?.Name ?? "",
                    Unit = i.Unit,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                }).ToList() ?? new List<MaterialIssueItemResponse>(),

                DisbursementRequestId = permission.DisbursementRequestId,
                DisbursementRequestNumber = permission.DisbursementRequest?.Number ?? "",

                DailyRestriction = permission.DailyRestriction != null ? new PartialDailyRestrictionResponse
                {
                    Id = permission.DailyRestriction.Id,
                    RestrictionNumber = permission.DailyRestriction.RestrictionNumber,
                    RestrictionDate = permission.DailyRestriction.RestrictionDate,
                    AccountingGuidanceName = permission.DailyRestriction.AccountingGuidance.ToString(),
                    Amount = totalAmount,
                    From = permission.Store?.Name ?? "",
                    To = targetName,
                    Number = permission.PermissionNumber,
                    Details = permission.DailyRestriction.Details?.Select(d => new DailyRestrictionDetailResponse
                    {
                        Id = d.Id,
                        AccountId = d.AccountId,
                        AccountName = d.Account?.NameAR ?? d.Account?.NameEN,
                        CostCenterId = d.CostCenterId,
                        Debit = d.Debit,
                        Credit = d.Credit,
                        Note = d.Note,
                    }).ToList() ?? [],
                } : new(),

                CreatedById = permission.CreatedById,
                UpdatedById = permission.UpdatedById,
                CreatedBy = permission.CreatedBy,
                UpdatedBy = permission.UpdatedBy,
                CreatedOn = permission.CreatedOn,
                UpdatedOn = permission.UpdatedOn
            };

            return ApiResponse<MaterialIssuePermissionResponse>.Success(AppErrors.Success, response);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, MaterialIssuePermissionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var permission = await _unitOfWork.Repository<MaterialIssuePermission>()
                    .Query(x => x.Id == id && !x.IsDeleted, false)
                    .Include(x => x.Items)
                        .ThenInclude(i => i.Batches)
                    .FirstOrDefaultAsync(cancellationToken);

                if (permission == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (!Enum.TryParse<MaterialIssueType>(request.Type, true, out var issueType))
                    return ApiResponse<string>.Failure(AppErrors.InvalidType);

                var (targetId, targetName, targetAccountId) = await ResolveTargetAsync(issueType, request.StoreId, request.TargetId, cancellationToken);
                if (targetId is null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                foreach (var oldItem in permission.Items)
                {
                    var item = await _unitOfWork.Repository<Item>().GetByIdAsync(oldItem.ItemId, cancellationToken);
                    if (item != null)
                    {
                        item.CurrentBalance += (long)oldItem.Quantity;
                        _unitOfWork.Repository<Item>().Update(item);
                    }

                    foreach (var batch in oldItem.Batches)
                    {
                        var itemBatch = await _unitOfWork.Repository<ItemBatch>().GetByIdAsync(batch.ItemBatchId, cancellationToken);
                        if (itemBatch != null)
                        {
                            itemBatch.RemainingQuantity += batch.Quantity;
                            _unitOfWork.Repository<ItemBatch>().Update(itemBatch);
                        }
                    }
                }

                _unitOfWork.Repository<MaterialIssueBatch>().RemoveRange(permission.Items.SelectMany(i => i.Batches));
                _unitOfWork.Repository<MaterialIssueItem>().RemoveRange(permission.Items);
                await _unitOfWork.CompleteAsync(cancellationToken);

                permission.Items = new List<MaterialIssueItem>();
                foreach (var reqItem in request.Items)
                {
                    var item = await _unitOfWork.Repository<Item>().GetByIdAsync(reqItem.ItemId, cancellationToken);
                    if (item == null)
                        return ApiResponse<string>.Failure(new ErrorModel($"الصنف رقم {reqItem.ItemId} غير موجود", AppStatusCode.NotFound));

                    if (reqItem.Quantity > item.CurrentBalance)
                        return ApiResponse<string>.Failure(new ErrorModel($"الكمية المطلوبة ({reqItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي ({item.CurrentBalance})", AppStatusCode.Failed));

                    decimal qtyToIssue = reqItem.Quantity;
                    decimal totalCost = 0m;

                    var batches = await _unitOfWork.Repository<ItemBatch>()
                        .Query(b => b.ItemId == item.Id && b.RemainingQuantity > 0)
                        .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue)
                        .ThenBy(b => b.Id)
                        .ToListAsync(cancellationToken);

                    var newItem = new MaterialIssueItem
                    {
                        ItemId = reqItem.ItemId,
                        Unit = reqItem.Unit,
                        Quantity = reqItem.Quantity,
                        Batches = new List<MaterialIssueBatch>()
                    };

                    foreach (var batch in batches)
                    {
                        if (qtyToIssue <= 0) break;

                        var takeQty = Math.Min(qtyToIssue, batch.RemainingQuantity);
                        batch.RemainingQuantity -= takeQty;
                        qtyToIssue -= takeQty;

                        totalCost += takeQty * batch.UnitCost;

                        var issueBatch = new MaterialIssueBatch
                        {
                            ItemBatchId = batch.Id,
                            Quantity = takeQty,
                            UnitCost = batch.UnitCost
                        };

                        newItem.Batches.Add(issueBatch);
                        _unitOfWork.Repository<ItemBatch>().Update(batch);
                    }

                    if (qtyToIssue > 0)
                        return ApiResponse<string>.Failure(new ErrorModel($"لا توجد كمية كافية للصنف '{item.Name}'", AppStatusCode.Failed));

                    newItem.UnitPrice = totalCost / newItem.Quantity;
                    newItem.TotalPrice = totalCost;
                    item.CurrentBalance -= (long)newItem.Quantity;
                    _unitOfWork.Repository<Item>().Update(item);

                    permission.Items.Add(newItem);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                var restrictionRepo = _unitOfWork.Repository<DailyRestriction>();
                var restriction = await restrictionRepo.GetByIdAsync(permission.DailyRestrictionId ?? 0, cancellationToken);
                if (restriction != null)
                {
                    restriction.RestrictionDate = request.PermissionDate;
                    restriction.Description = $"تعديل إذن صرف مواد رقم {permission.PermissionNumber}";
                    restriction.Details = new List<DailyRestrictionDetail>
                {
                    new()
                    {
                        AccountId = targetAccountId,
                        Debit = permission.Items.Sum(i => i.TotalPrice),
                        Credit = 0,
                        From = permission.Store?.Name,
                        To = targetName
                    },
                    new()
                    {
                        AccountId = permission.Store.AccountId,
                        Debit = 0,
                        Credit = permission.Items.Sum(i => i.TotalPrice),
                        From = targetName,
                        To = permission.Store?.Name
                    }
                };
                    restrictionRepo.Update(restriction);
                }

                permission.Type = issueType;
                permission.TargetId = targetId;
                permission.PermissionDate = request.PermissionDate;
                permission.StoreId = request.StoreId;
                permission.Notes = request.Notes;
                permission.DisbursementRequestId = request.DisbursementRequestId;

                _unitOfWork.Repository<MaterialIssuePermission>().Update(permission);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, permission.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var permission = await _unitOfWork.Repository<MaterialIssuePermission>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Items)
                        .ThenInclude(i => i.Batches)
                    .Include(x => x.Store)
                    .FirstOrDefaultAsync(cancellationToken);

                if (permission == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var isDeleting = !permission.IsDeleted;
                permission.IsDeleted = isDeleting;

                foreach (var itemEntry in permission.Items)
                {
                    var item = await _unitOfWork.Repository<Item>().GetByIdAsync(itemEntry.ItemId, cancellationToken);
                    if (item == null) continue;

                    foreach (var issueBatch in itemEntry.Batches)
                    {
                        var batch = await _unitOfWork.Repository<ItemBatch>().GetByIdAsync(issueBatch.ItemBatchId, cancellationToken);
                        if (batch != null)
                        {
                            batch.RemainingQuantity += isDeleting ? issueBatch.Quantity : -issueBatch.Quantity;
                            _unitOfWork.Repository<ItemBatch>().Update(batch);
                        }
                    }

                    item.CurrentBalance += isDeleting ? (long)itemEntry.Quantity : -(long)itemEntry.Quantity;
                    _unitOfWork.Repository<Item>().Update(item);
                }

                if (permission.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>().GetByIdAsync(permission.DailyRestrictionId.Value, cancellationToken);
                    if (restriction != null)
                    {
                        restriction.IsDeleted = isDeleting;
                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }

                _unitOfWork.Repository<MaterialIssuePermission>().Update(permission);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<MaterialIssuePermission>> CreateMaterialIssuePermissionWithoutRestrictionAsync(MaterialIssuePermissionRequest request,CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<MaterialIssueType>(request.Type, true, out var issueType))
                throw new Exception("نوع إذن الصرف غير صحيح");

            var store = await _unitOfWork.Repository<Store>()
                .GetByIdAsync(request.StoreId, cancellationToken);
            if (store == null)
                throw new Exception("المخزن غير موجود");

            var (targetId, targetName, targetAccountId) =
                await ResolveTargetAsync(issueType, request.StoreId, request.TargetId, cancellationToken);

            if (issueType != MaterialIssueType.Waste && !targetAccountId.HasValue)
                throw new Exception("الحساب المحاسبي للجهة المستهدفة غير موجود");

            foreach (var reqItem in request.Items)
            {
                var item = await _unitOfWork.Repository<Item>()
                    .GetByIdAsync(reqItem.ItemId, cancellationToken);
                if (item == null)
                    throw new Exception($"الصنف رقم {reqItem.ItemId} غير موجود");

                if (reqItem.Quantity > item.CurrentBalance)
                    throw new Exception($"الكمية المطلوبة ({reqItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي ({item.CurrentBalance})");
            }

            var permission = new MaterialIssuePermission
            {
                PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                PermissionDate = request.PermissionDate ?? DateTime.UtcNow,
                Notes = request.Notes,
                StoreId = request.StoreId,
                Type = issueType,
                TargetId = targetId,
                DisbursementRequestId = request.DisbursementRequestId,
                IsAutoIssue = true,
                DailyRestrictionId = null
            };

            await _unitOfWork.Repository<MaterialIssuePermission>().AddAsync(permission, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            foreach (var reqItem in request.Items)
            {
                var item = await _unitOfWork.Repository<Item>()
                    .GetByIdAsync(reqItem.ItemId, cancellationToken);

                decimal qtyToIssue = reqItem.Quantity;
                decimal totalIssueCost = 0m;

                var issueItem = new MaterialIssueItem
                {
                    MaterialIssuePermissionId = permission.Id,
                    ItemId = reqItem.ItemId,
                    Quantity = reqItem.Quantity,
                    Unit = reqItem.Unit
                };

                await _unitOfWork.Repository<MaterialIssueItem>()
                    .AddAsync(issueItem, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var batches = await _unitOfWork.Repository<ItemBatch>()
                    .Query(b =>
                        b.ItemId == item!.Id &&
                        b.StoreId == request.StoreId &&
                        b.RemainingQuantity > 0)
                    .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue)
                    .ThenBy(b => b.Id)
                    .ToListAsync(cancellationToken);

                foreach (var batch in batches)
                {
                    if (qtyToIssue <= 0) break;

                    var takeQty = Math.Min(qtyToIssue, batch.RemainingQuantity);
                    batch.RemainingQuantity -= takeQty;
                    qtyToIssue -= takeQty;
                    totalIssueCost += takeQty * batch.UnitCost;

                    await _unitOfWork.Repository<MaterialIssueBatch>()
                        .AddAsync(new MaterialIssueBatch
                        {
                            MaterialIssueItemId = issueItem.Id,
                            ItemBatchId = batch.Id,
                            BatchNumber = batch.BatchNumber,
                            Quantity = takeQty,
                            UnitCost = batch.UnitCost
                        }, cancellationToken);

                    _unitOfWork.Repository<ItemBatch>().Update(batch);
                }

                if (qtyToIssue > 0)
                    throw new Exception($"لا توجد كمية كافية للصنف '{item!.Name}'");

                issueItem.UnitPrice = totalIssueCost / issueItem.Quantity;
                issueItem.TotalPrice = totalIssueCost;

                item!.CurrentBalance -= (long)issueItem.Quantity;
                _unitOfWork.Repository<Item>().Update(item);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return ApiResponse<MaterialIssuePermission>.Success(AppErrors.AddSuccess, permission);

        }


        private async Task<string> GeneratePermissionNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<MaterialIssuePermission>()
                .CountAsync(x => x.PermissionDate.HasValue && x.PermissionDate.Value.Year == year, cancellationToken);
            return $"MI-{year}-{(count + 1):D5}";
        }

        private async Task<(int? TargetId, string TargetName, int? AccountId)>ResolveTargetAsync(MaterialIssueType type,int storeId,int? targetId,CancellationToken cancellationToken)
        {
            var settingsResult = await _settingsService.GetAsync(cancellationToken);

            var inventoryLossAccountId = settingsResult.Result?.InventoryLossAccountId;

            if (inventoryLossAccountId == null)
            {
                throw new Exception("حساب خسائر فرق الجرد غير معرف في الإعدادات");
            }
            switch (type)
            {
                case MaterialIssueType.StoreTransfer:
                    {
                        var targetStore = await _unitOfWork.Repository<Store>()
                            .GetByIdAsync(targetId ?? 0, cancellationToken);

                        if (targetStore == null)
                            throw new Exception("المخزن المحول إليه غير موجود");

                        return (
                            targetStore.Id,
                            targetStore.Name,
                            targetStore.AccountId
                        );
                    }

                case MaterialIssueType.Waste:
                    {
                        var store = await _unitOfWork.Repository<Store>()
                            .GetByIdAsync(storeId, cancellationToken);

                        if (store == null)
                            throw new Exception("المخزن غير موجود");

                        return (
                            store.Id,
                            "هالك",
                            store.AccountId
                        );
                    }

                case MaterialIssueType.DoctorTransfer:
                    {
                        var doctor = await _unitOfWork.Repository<Doctor>()
                            .GetByIdAsync(targetId ?? 0, cancellationToken);

                        if (doctor == null)
                            throw new Exception("الطبيب غير موجود");

                        if (!doctor.AccountId.HasValue)
                            throw new Exception("الطبيب ليس له حساب محاسبي");

                        return (
                            doctor.Id,
                            doctor.FullName,
                            doctor.AccountId.Value
                        );
                    }
                case MaterialIssueType.ShortageFromStockCount:
                    {
                        var store = await _unitOfWork.Repository<Store>()
                            .GetByIdAsync(storeId, cancellationToken);

                        if (store == null)
                            throw new Exception("المخزن غير موجود");

                        return (
                            store.Id,
                            "عجز جرد مخزن",
                            inventoryLossAccountId 
                        );
                    }

                //case MaterialIssueType.Department:
                //    {
                //        var department = await _unitOfWork.Repository<Department>()
                //            .GetByIdAsync(targetId ?? 0, cancellationToken);

                //        if (department == null)
                //            throw new Exception("القسم غير موجود");

                //        if (!department.AccountId.HasValue)
                //            throw new Exception("القسم ليس له حساب محاسبي");

                //        return (
                //            department.Id,
                //            department.Name,
                //            department.AccountId.Value
                //        );
                //    }

                default:
                    throw new Exception("نوع إذن الصرف غير مدعوم");
            }
        }
    }
}
