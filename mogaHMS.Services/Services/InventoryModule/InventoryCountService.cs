using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.Inventory.MaterialIssues;
using mogaHMS.Domain.Contracts.Inventory.ReceiptPermissions;
using mogaHMS.Domain.Contracts.Inventory.Stores;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Enums;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.InventoryModule
{
    public class InventoryCountService : IInventoryCountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDailyRestrictionService _dailyRestrictionService;
        private readonly IReceiptPermissionService _receiptPermissionService;
        private readonly IMaterialIssuePermissionService _issueVoucherService;
        public InventoryCountService(IUnitOfWork unitOfWork , IDailyRestrictionService dailyRestrictionService , IReceiptPermissionService receiptPermissionService, IMaterialIssuePermissionService issueVoucherService)
        {
            _unitOfWork = unitOfWork;
            _dailyRestrictionService = dailyRestrictionService;
            _receiptPermissionService = receiptPermissionService;
            _issueVoucherService = issueVoucherService;
        }

        public async Task<ApiResponse<List<StockSheetItemResponse>>> GetStockSheetAsync( int storeId, CancellationToken cancellationToken = default)
        {
            var items = await _unitOfWork.Repository<ItemBatch>()
                .Query(b => b.StoreId == storeId)
                .GroupBy(b => new { b.ItemId, b.Item.Name })
                .Select(g => new StockSheetItemResponse
                {
                    ItemId = g.Key.ItemId,
                    ItemName = g.Key.Name,
                    SystemQuantity = g.Sum(x => x.RemainingQuantity)
                })
                .OrderBy(x => x.ItemName)
                .ToListAsync(cancellationToken);

            return ApiResponse<List<StockSheetItemResponse>>
                .Success(AppErrors.Success, items);
        }

        public async Task<ApiResponse<List<InventoryCountResponse>>> GetAllStockCountsAsync( CancellationToken cancellationToken = default)
        {
            var counts = await _unitOfWork.Repository<InventoryCount>()
                .Query()
                .Include(c => c.Store)
                .Include(c => c.DailyRestriction)
                .ThenInclude(r => r.Details)
                .OrderByDescending(c => c.CountDate)
                .Select(c => new
                {
                    c.Id,
                    c.CountDate,
                    c.Notes,
                    StoreName = c.Store.Name,

                    ShortageValue = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details
                            .Where(d => d.AccountId == 74)
                            .Sum(d => d.Debit ?? 0)
                        : 0,

                    SurplusValue = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details
                            .Where(d => d.AccountId == 73)
                            .Sum(d => d.Credit ?? 0)
                        : 0,

                    TotalDebit = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details.Sum(d => d.Debit ?? 0)
                        : 0,

                    TotalCredit = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details.Sum(d => d.Credit ?? 0)
                        : 0
                })
                .Select(x => new InventoryCountResponse
                {
                    Id = x.Id,
                    Date = x.CountDate,
                    Description = x.Notes,
                    StoreName = x.StoreName,

                    TotalDebit = x.TotalDebit,
                    TotalCredit = x.TotalCredit,

                    ShortageValue = x.ShortageValue,
                    SurplusValue = x.SurplusValue,

                    HasIssues = x.ShortageValue > 0 || x.SurplusValue > 0,
                    StatusLabel = x.ShortageValue > 0 && x.SurplusValue > 0
                        ? "زيادة وعجز"
                        : x.ShortageValue > 0
                            ? "عجز"
                            : x.SurplusValue > 0
                                ? "زيادة"
                                : "سليم"
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<List<InventoryCountResponse>>
                .Success(AppErrors.Success, counts);
        }

        public async Task<ApiResponse<InventoryCountDetailsResponse>> GetStockCountByIdAsync( int id, CancellationToken cancellationToken = default)
        {
            var count = await _unitOfWork.Repository<InventoryCount>()
                .Query(c => c.Id == id)
                .Include(c => c.Store)
                .Include(c => c.Items)
                    .ThenInclude(i => i.Item)
                .FirstOrDefaultAsync(cancellationToken);

            if (count == null)
                return ApiResponse<InventoryCountDetailsResponse>.Failure(AppErrors.NotFound);

            var response = new InventoryCountDetailsResponse
            {
                Id = count.Id,
                Date = count.CountDate,
                Notes = count.Notes,
                StoreName = count.Store.Name,
                Status = count.Status.ToString()
            };

            foreach (var item in count.Items)
            {
                var diff = item.Difference;

                response.Items.Add(new InventoryCountItemResponse
                {
                    ItemId = item.ItemId,
                    ItemName = item.Item.Name,

                    SystemQuantity = item.SystemQuantity,
                    ActualQuantity = item.ActualQuantity,
                    Difference = diff,

                    HasIssue = diff != 0,
                    StatusLabel = diff == 0
                        ? "سليم"
                        : diff > 0
                            ? "زيادة"
                            : "عجز"
                });

                if (diff > 0)
                    response.TotalSurplus += diff;

                if (diff < 0)
                    response.TotalShortage += Math.Abs(diff);
            }

            return ApiResponse<InventoryCountDetailsResponse>
                .Success(AppErrors.Success, response);
        }


        public async Task<ApiResponse<PartialDailyRestrictionResponse>> ExecuteStockCountAsync(
            InventoryStockCountRequest request,
            CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var storeRepo = _unitOfWork.Repository<Store>();
                var itemRepo = _unitOfWork.Repository<Item>();
                var batchRepo = _unitOfWork.Repository<ItemBatch>();
                var countRepo = _unitOfWork.Repository<InventoryCount>();
                var countItemRepo = _unitOfWork.Repository<InventoryCountItem>();

                // ===== 1) Validate Store =====
                var store = await storeRepo.GetByIdAsync(request.StoreId, cancellationToken);
                if (store == null)
                {
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(
                        new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));
                }

                // ===== 2) Get System Quantities =====
                var systemQtyMap = await batchRepo
                    .Query(b => b.StoreId == store.Id)
                    .GroupBy(b => b.ItemId)
                    .Select(g => new
                    {
                        ItemId = g.Key,
                        Qty = g.Sum(x => x.RemainingQuantity)
                    })
                    .ToDictionaryAsync(x => x.ItemId, x => x.Qty, cancellationToken);

                // ===== 3) Create Inventory Header =====
                var countHeader = new InventoryCount
                {
                    StoreId = store.Id,
                    Notes = request.Notes,
                    Status = InventoryCountStatus.Draft,
                    CountDate = DateTime.UtcNow
                };

                await countRepo.AddAsync(countHeader, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // ===== 4) Save Lines =====
                foreach (var line in request.Items)
                {
                    var item = await itemRepo
                        .Query(i => i.Id == line.ItemId)
                        .Include(i => i.Unit)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cancellationToken);

                    if (item == null)
                        throw new Exception($"الصنف رقم {line.ItemId} غير موجود");

                    if (item.Unit == null)
                        throw new Exception($"وحدة الصنف غير معرفة للصنف {item.Name}");

                    var countLine = new InventoryCountItem
                    {
                        InventoryCountId = countHeader.Id,
                        ItemId = line.ItemId,
                        SystemQuantity = systemQtyMap.GetValueOrDefault(line.ItemId),
                        ActualQuantity = line.ActualQuantity
                    };

                    await countItemRepo.AddAsync(countLine, cancellationToken);

                    // تحميل الـ navigation
                    countHeader.Items.Add(countLine);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                // ===== 5) Apply Settlements =====

                var savedLines = await countItemRepo
                    .Query(l => l.InventoryCountId == countHeader.Id)
                    .Include(l => l.Item)
                        .ThenInclude(i => i.Unit)
                    .ToListAsync(cancellationToken);

                foreach (var invLine in savedLines)
                {
                    var diff = invLine.Difference;
                    if (diff == 0) continue;

                    var itemId = invLine.ItemId;

                    // ❗ تحميل الصنف بدون tracking conflict
                    var itemEntity = await itemRepo
                        .Query(i => i.Id == itemId)
                        .Include(i => i.Unit)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cancellationToken);

                    if (itemEntity == null)
                        throw new Exception($"الصنف {itemId} غير موجود");

                    // ----------- 🔺 زيادة جرد -----------
                    if (diff > 0)
                    {
                        var receiptDto = new ReceiptPermissionRequest
                        {
                            DocumentNumber = await GenerateStockCountDocumentNumberAsync(cancellationToken),
                            PermissionDate = DateTime.UtcNow,
                            StoreId = store.Id,
                            Notes = $"تسوية زيادة جرد للصنف {itemEntity.Name}",
                            ReceiptType = ReceiptType.SurplusFromStockCount,

                            Items = new List<ReceiptPermissionItemRequest>
                            {
                                new()
                                {
                                    ItemId = itemEntity.Id,
                                    Unit = itemEntity.Unit!.Name,
                                    Quantity = diff,
                                    UnitPrice = itemEntity.AverageCost,
                                    TotalPrice = diff * itemEntity.AverageCost
                                }
                            }
                        };

                        // 1) إنشاء إذن الاستلام
                        var receiptResponse = await _receiptPermissionService
                                                    .CreateAsync(receiptDto, cancellationToken);

                        if (!receiptResponse.IsSuccess)
                            throw new Exception(receiptResponse.Message);

                        // 2) إنشاء القيد الصحيح
                        var increaseAmount = diff * itemEntity.AverageCost;

                        var increaseRestriction = new DailyRestriction
                        {
                            RestrictionNumber =
                                await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),

                            RestrictionDate = DateTime.UtcNow,
                            AccountingGuidance = AccountingGuidances.Stores,
                            RestrictionType = RestrictionTypes.DoubleEntry,

                            Description = $"قيد تسوية زيادة جرد – إذن {receiptResponse.Result.Number}",

                            Details = new List<DailyRestrictionDetail>
                            {
                                new()
                                {
                                    AccountId = store.AccountId,
                                    Debit = increaseAmount,
                                    Credit = 0,
                                    Note = $"استلام زيادة جرد للصنف {itemEntity.Name}"
                                },
                                new()
                                {
                                    AccountId = 73,
                                    Debit = 0,
                                    Credit = increaseAmount,
                                    Note = $"أرباح فروق الجرد للصنف {itemEntity.Name}"
                                }
                            }
                        };

                        // 3) حفظ القيد
                        await _unitOfWork.Repository<DailyRestriction>()
                                         .AddAsync(increaseRestriction, cancellationToken);

                        await _unitOfWork.CompleteAsync(cancellationToken);

                        // 4) ربط الإذن نفسه بالقيد على الـENTITY الحقيقي
                        var receiptEntity = await _unitOfWork.Repository<ReceiptPermission>().GetByIdAsync(receiptResponse.Result.Id!.Value, cancellationToken);

                        if (receiptEntity != null)
                        {
                            receiptEntity.DailyRestrictionId = increaseRestriction.Id;

                            _unitOfWork.Repository<ReceiptPermission>()
                                       .Update(receiptEntity);

                            await _unitOfWork.CompleteAsync(cancellationToken);
                        }

                        // 5) ربط سطر الجرد بالقيد
                        var invHeaderEntity = await _unitOfWork.Repository<InventoryCount>()
                                                    .GetByIdAsync(countHeader.Id,
                                                                  cancellationToken);

                        if (invHeaderEntity != null)
                        {
                            invHeaderEntity.DailyRestrictionId = increaseRestriction.Id;
                            _unitOfWork.Repository<InventoryCount>()
                                       .Update(invHeaderEntity);

                            await _unitOfWork.CompleteAsync(cancellationToken);
                        }
                    }


                    // ----------- 🔻 عجز جرد -----------
                    else
                    {
                        var shortageQty = Math.Abs(diff);

                        // FEFO deduction
                        var batches = await batchRepo
                            .Query(b => b.ItemId == itemEntity.Id &&
                                        b.StoreId == store.Id &&
                                        b.RemainingQuantity > 0)
                            .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue)
                            .ThenBy(b => b.Id)
                            .ToListAsync(cancellationToken);

                        decimal toDeduct = shortageQty;

                        foreach (var batch in batches)
                        {
                            if (toDeduct <= 0) break;

                            var take = Math.Min(batch.RemainingQuantity, toDeduct);

                            batch.RemainingQuantity -= take;
                            toDeduct -= take;

                            batchRepo.Update(batch);
                        }

                        if (toDeduct > 0)
                            throw new Exception($"كمية العجز أكبر من المتاح للصنف {itemEntity.Name}");

                        await _unitOfWork.CompleteAsync(cancellationToken);

                        var shortageAmount = shortageQty * itemEntity.AverageCost;

                        var shortageRestriction = new DailyRestriction
                        {
                            RestrictionNumber =
                                await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),

                            RestrictionDate = DateTime.UtcNow,
                            AccountingGuidance = AccountingGuidances.Stores,
                            RestrictionType = RestrictionTypes.DoubleEntry,

                            Description = $"قيد تسوية عجز جرد – الصنف {itemEntity.Name}",

                            Details = new List<DailyRestrictionDetail>
                    {
                        new()
                        {
                            AccountId = 74,
                            Debit = shortageAmount,
                            Credit = 0,
                            Note = $"عجز جرد للصنف {itemEntity.Name}"
                        },
                        new()
                        {
                            AccountId = store.AccountId,
                            Debit = 0,
                            Credit = shortageAmount,
                            Note = $"تحميل العجز على المخزن"
                        }
                    }
                        };

                        await _unitOfWork.Repository<DailyRestriction>()
                            .AddAsync(shortageRestriction, cancellationToken);

                        await _unitOfWork.CompleteAsync(cancellationToken);

                        itemEntity.CurrentBalance -= (long)shortageQty;
                        itemRepo.Update(itemEntity);
                    }
                }

                // ===== حذف جزء قيد الهيدر بالكامل — لا يوجد guidance إجمالي =====

                // ===== 6) اعتماد الجرد =====
                countHeader.Status = InventoryCountStatus.Approved;
                countRepo.Update(countHeader);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<PartialDailyRestrictionResponse>.Success(
                    AppErrors.Success,
                    new PartialDailyRestrictionResponse
                    {
                        Id = countHeader.Id,
                        Amount = 0,
                        From = "تسوية جرد",
                        To = store.Name,
                        RestrictionNumber = "—",
                        AccountingGuidanceName = "أذون الجرد"
                    });
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);

                return ApiResponse<PartialDailyRestrictionResponse>
                    .Failure(AppErrors.TransactionFailed);
            }
        }



        private async Task<string> GenerateStockCountDocumentNumberAsync( CancellationToken ct)
        {
            var repo = _unitOfWork.Repository<ReceiptPermission>();
            var year = DateTime.Now.Year;
            var existingCount = await repo.Query(x =>
                    x.PermissionDate!.Value.Date == DateTime.UtcNow.Date &&
                    x.Type == ReceiptType.SurplusFromStockCount).CountAsync(ct);

            return $"SC-{year}-{(existingCount + 1):D5}";

        }
    }
}