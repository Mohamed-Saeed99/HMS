using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.AccountingModule.DispensePermission;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class DispensePermissionService(
        IUnitOfWork unitOfWork,
        IDailyRestrictionService dailyRestrictionService,
        ILogger<DispensePermissionService> logger) : IDispensePermissionService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
        private readonly ILogger<DispensePermissionService> _logger = logger;

        public async Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(
        DispensePermissionRequest request,
        CancellationToken cancellationToken = default)
        {
            try
            {
                var treasury = await _unitOfWork.Repository<Treasury>()
                    .GetByIdAsync(request.TreasuryId, cancellationToken);
                if (treasury is null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TreasuryNotFound);

                var account = await _unitOfWork.Repository<AccountTree>()
                    .GetByIdAsync(request.AccountId, cancellationToken);
                if (account is null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.AccountNotFound);

                var costCenter = await _unitOfWork.Repository<CostCenterTree>()
                    .GetByIdAsync(request.CostCenterId, cancellationToken);
                if (costCenter is null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.CostCenterNotFound);

                ReceiptPermission? receiptPermission = null;
                if (request.ReceiptPermissionId != null && request.HasReceiptPermission)
                {
                    receiptPermission = await _unitOfWork.Repository<ReceiptPermission>()
                        .Query(rp => rp.Id == request.ReceiptPermissionId && !rp.IsDeleted, false)
                        .Include(x => x.Items)
                        .Include(x => x.Payments)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (receiptPermission == null)
                        return ApiResponse<PartialDailyRestrictionResponse>.Failure(
                            new ErrorModel("اذن الاستلام غير موجود", AppStatusCode.NotFound));
                }

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var dispenseNumber = await GenerateDispenseNumber(cancellationToken);
                var documentNumber = dispenseNumber;

                var permission = new DispensePermission
                {
                    DispensePermissionNumber = dispenseNumber,
                    Date = request.Date,
                    CostCenterId = request.CostCenterId,
                    DispenseTo = request.DispenseTo,
                    AccountId = request.AccountId,
                    Notes = request.Notes,
                    TreasuryId = request.TreasuryId,
                    Amount = request.Amount,
                    HasReceiptPermission = request.HasReceiptPermission,
                    ReceiptPermissionId = request.ReceiptPermissionId,
                };

                await _unitOfWork.Repository<DispensePermission>().AddAsync(permission, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var lastMovement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.TreasuryId == request.TreasuryId && !x.IsClosed)
                    .OrderByDescending(x => x.Id)
                    .AsTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastMovement == null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(
                        new ErrorModel("لا توجد حركة خزينة مفتوحة", AppStatusCode.NotFound));

                if (lastMovement.Balance < request.Amount)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(
                        new ErrorModel("رصيد الخزينة غير كافٍ لإتمام عملية الصرف", AppStatusCode.Failed));

                var treasuryOperation = new TreasuryOperation
                {
                    Date = request.Date,
                    Amount = request.Amount,
                    Description = request.Notes,
                    TreasuryId = request.TreasuryId,
                    ReceivedFrom = request.DispenseTo,
                    TransactionType = TransactionType.Debit,
                    DocumentNumber = documentNumber,
                    AccountId = request.AccountId,
                    TreasuryMovementId = lastMovement.Id,
                };

                lastMovement.TotalDebits += request.Amount;
                lastMovement.Balance -= request.Amount;
                treasury.CurrentBalance = lastMovement.Balance;

                _unitOfWork.Repository<TreasuryMovement>().Update(lastMovement);
                _unitOfWork.Repository<Treasury>().Update(treasury);
                await _unitOfWork.Repository<TreasuryOperation>().AddAsync(treasuryOperation, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                if (receiptPermission != null)
                {
                    var receiptPayment = new ReceiptPayment
                    {
                        ReceiptPermissionId = receiptPermission.Id,
                        Amount = request.Amount,
                        PaymentDate = DateTime.UtcNow,
                        PaymentType = PaymentType.Cash,
                        DocumentNumber = documentNumber
                    };
                    await _unitOfWork.Repository<ReceiptPayment>().AddAsync(receiptPayment, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);

                    receiptPermission.PaidAmount = receiptPermission.Payments?.Sum(p => p.Amount) ?? 0m;
                    var receiptTotal = receiptPermission.Items?.Sum(i => i.TotalPrice) ?? 0m;
                    receiptPermission.RemainingAmount = Math.Max(0, receiptTotal - receiptPermission.PaidAmount);
                    receiptPermission.IsPaid = receiptPermission.PaidAmount >= receiptTotal;

                    _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                var dailyRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    DocumentNumber = documentNumber,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Treasury,
                    RestrictionDate = request.Date,
                    Description = request.Notes,
                    Details = new List<DailyRestrictionDetail>
                {
                    new()
                    {
                        AccountId = request.AccountId,
                        CostCenterId = request.CostCenterId,
                        Debit = request.Amount,
                        Credit = 0,
                        Note = $"مدين: صرف نقدي بقيمة {request.Amount:N2} لـ {request.DispenseTo} (إذن صرف رقم {dispenseNumber}) من الخزينة {treasury.Name}",
                        From = treasury.Name,
                        To = request.DispenseTo
                    },
                    new()
                    {
                        AccountId = treasury.AccountId,
                        CostCenterId = request.CostCenterId,
                        Debit = 0,
                        Credit = request.Amount,
                        Note = $"دائن: خصم من رصيد الخزينة {treasury.Name} بقيمة {request.Amount:N2} لإذن صرف رقم {dispenseNumber} إلى {request.DispenseTo}",
                        From = treasury.Name,
                        To = request.DispenseTo
                    }
                }
                };

                await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                permission.DailyRestrictionId = dailyRestriction.Id;
                _unitOfWork.Repository<DispensePermission>().Update(permission);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var response = new PartialDailyRestrictionResponse
                {
                    Id = permission.Id,
                    AccountingGuidanceName = AccountingGuidances.Treasury.ToString(),
                    Amount = request.Amount,
                    From = treasury.Name,
                    To = request.DispenseTo,
                    RestrictionDate = dailyRestriction.RestrictionDate,
                    RestrictionNumber = dailyRestriction.RestrictionNumber,
                    Number = dispenseNumber
                };

                return ApiResponse<PartialDailyRestrictionResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError($"Error while adding dispense permission: {ex}");
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                if (id <= 0)
                    return ApiResponse<string>.Failure(new ErrorModel("رقم إذن الصرف غير صحيح", AppStatusCode.Failed));

                var permission = await _unitOfWork.Repository<DispensePermission>()
                    .Query(x => x.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (permission == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                bool isDeleting = !permission.IsDeleted;
                permission.IsDeleted = isDeleting;

                if (!permission.TreasuryId.HasValue)
                    return ApiResponse<string>.Failure(new ErrorModel("لم يتم تحديد الخزينة", AppStatusCode.Failed));

                var treasury = await _unitOfWork.Repository<Treasury>()
                    .GetByIdAsync(permission.TreasuryId.Value, cancellationToken);

                var treasuryOperation = await _unitOfWork.Repository<TreasuryOperation>()
                    .Query(x => x.DocumentNumber == permission.DispensePermissionNumber && x.TreasuryId == treasury.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (treasuryOperation != null)
                {
                    treasuryOperation.IsDeleted = isDeleting;
                    _unitOfWork.Repository<TreasuryOperation>().Update(treasuryOperation);
                }

                var lastMovement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.TreasuryId == permission.TreasuryId && !x.IsClosed)
                    .OrderByDescending(x => x.Id)
                    .AsTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastMovement != null)
                {
                    if (isDeleting)
                    {
                        lastMovement.TotalDebits -= permission.Amount;
                        lastMovement.Balance += permission.Amount;
                        treasury.CurrentBalance = lastMovement.Balance;
                    }
                    else
                    {
                        lastMovement.TotalDebits += permission.Amount;
                        lastMovement.Balance -= permission.Amount;
                        treasury.CurrentBalance = lastMovement.Balance;
                    }

                    _unitOfWork.Repository<TreasuryMovement>().Update(lastMovement);
                    _unitOfWork.Repository<Treasury>().Update(treasury);
                }

                if (permission.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>()
                        .GetByIdAsync(permission.DailyRestrictionId.Value, cancellationToken);

                    if (restriction != null)
                    {
                        restriction.IsDeleted = isDeleting;
                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }

                if (permission.ReceiptPermissionId.HasValue && permission.HasReceiptPermission)
                {
                    var receiptPermission = await _unitOfWork.Repository<ReceiptPermission>()
                        .Query(rp => rp.Id == permission.ReceiptPermissionId.Value)
                        .Include(rp => rp.Payments)
                        .Include(rp => rp.Items)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (receiptPermission != null)
                    {
                        var payment = receiptPermission.Payments
                            .FirstOrDefault(p => p.DocumentNumber == permission.DispensePermissionNumber);

                        if (isDeleting)
                        {
                            if (payment != null)
                            {
                                _unitOfWork.Repository<ReceiptPayment>().Remove(payment);

                                receiptPermission.PaidAmount = receiptPermission.Payments
                                    .Where(p => p.Id != payment.Id)
                                    .Sum(p => p.Amount);

                                var receiptTotal = receiptPermission.Items?.Sum(i => i.TotalPrice) ?? 0m;
                                receiptPermission.RemainingAmount = Math.Max(0, receiptTotal - receiptPermission.PaidAmount);
                                receiptPermission.IsPaid = receiptPermission.PaidAmount >= receiptTotal;

                                _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
                            }
                        }
                        else
                        {
                            if (payment == null)
                            {
                                var newPayment = new ReceiptPayment
                                {
                                    ReceiptPermissionId = receiptPermission.Id,
                                    Amount = permission.Amount,
                                    PaymentDate = DateTime.UtcNow,
                                    PaymentType = PaymentType.Cash,
                                    DocumentNumber = permission.DispensePermissionNumber
                                };
                                await _unitOfWork.Repository<ReceiptPayment>().AddAsync(newPayment, cancellationToken);

                                receiptPermission.PaidAmount += permission.Amount;
                                var receiptTotal = receiptPermission.Items?.Sum(i => i.TotalPrice) ?? 0m;
                                receiptPermission.RemainingAmount = Math.Max(0, receiptTotal - receiptPermission.PaidAmount);
                                receiptPermission.IsPaid = receiptPermission.PaidAmount >= receiptTotal;

                                _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
                            }
                        }
                    }
                }

                _unitOfWork.Repository<DispensePermission>().Update(permission);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var message = isDeleting ? "تم حذف إذن الصرف بنجاح" : "تم استعادة إذن الصرف بنجاح";
                return ApiResponse<string>.Success(AppErrors.Success, message);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error toggling dispense permission.");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        //public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //            return ApiResponse<string>.Failure(new ErrorModel("Invalid dispense permission id.", AppStatusCode.Failed));

        //        var permission = await _unitOfWork.Repository<DispensePermission>()
        //            .GetByIdAsync(id, cancellationToken);

        //        if (permission == null)
        //            return ApiResponse<string>.Failure(AppErrors.NotFound);

        //        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        //        bool isDeleting = !permission.IsDeleted;
        //        permission.IsDeleted = isDeleting;

        //        if (!permission.TreasuryId.HasValue)
        //            return ApiResponse<string>.Failure(new ErrorModel("Treasury not assigned.", AppStatusCode.Failed));

        //        var treasury = await _unitOfWork.Repository<Treasury>()
        //            .GetByIdAsync(permission.TreasuryId.Value, cancellationToken);

        //        var lastMovement = await _unitOfWork.Repository<TreasuryMovement>()
        //            .Query(x => x.TreasuryId == permission.TreasuryId && !x.IsClosed)
        //            .OrderByDescending(x => x.Id)
        //            .FirstOrDefaultAsync(cancellationToken);

        //        if (lastMovement != null)
        //        {
        //            lastMovement.TotalDebits += isDeleting ? -permission.Amount : permission.Amount;
        //            lastMovement.Balance += isDeleting ? permission.Amount : -permission.Amount;
        //            treasury.CurrentBalance = lastMovement.Balance;

        //            _unitOfWork.Repository<TreasuryMovement>().Update(lastMovement);
        //            _unitOfWork.Repository<Treasury>().Update(treasury);
        //        }

        //        if (permission.DailyRestrictionId.HasValue)
        //        {
        //            var restriction = await _unitOfWork.Repository<DailyRestriction>()
        //                .GetByIdAsync(permission.DailyRestrictionId.Value, cancellationToken);

        //            if (restriction != null)
        //            {
        //                restriction.IsDeleted = isDeleting;
        //                _unitOfWork.Repository<DailyRestriction>().Update(restriction);
        //            }
        //        }

        //        if (permission.ReceiptPermissionId.HasValue && permission.HasReceiptPermission)
        //        {
        //            var receiptPermission = await _unitOfWork.Repository<ReceiptPermission>()
        //                .Query(rp => rp.Id == permission.ReceiptPermissionId.Value)
        //                .Include(rp => rp.Payments)
        //                .FirstOrDefaultAsync(cancellationToken);

        //            if (receiptPermission != null)
        //            {
        //                if (isDeleting)
        //                {
        //                    var payment = receiptPermission.Payments
        //                        .FirstOrDefault(p => p.DocumentNumber == permission.Id.ToString() &&
        //                                           p.ReceiptPermissionId == receiptPermission.Id);

        //                    if (payment != null)
        //                    {
        //                        _unitOfWork.Repository<ReceiptPayment>().Remove(payment);

        //                        receiptPermission.PaidAmount = receiptPermission.Payments
        //                            .Where(p => p.Id != payment.Id)
        //                            .Sum(p => p.Amount);

        //                        receiptPermission.RemainingAmount = Math.Max(0, receiptPermission.TotalAmount - receiptPermission.PaidAmount);
        //                        receiptPermission.IsPaid = receiptPermission.PaidAmount >= receiptPermission.TotalAmount;

        //                        _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
        //                    }
        //                }
        //                else
        //                {
        //                    var existingPayment = receiptPermission.Payments
        //                        .FirstOrDefault(p => p.DocumentNumber == permission.Id.ToString());

        //                    if (existingPayment == null)
        //                    {
        //                        var newPayment = new ReceiptPayment
        //                        {
        //                            ReceiptPermissionId = receiptPermission.Id,
        //                            Amount = permission.Amount,
        //                            PaymentDate = DateTime.UtcNow,
        //                            PaymentType = PaymentType.Cash,
        //                            DocumentNumber = permission.Id.ToString()
        //                        };
        //                        await _unitOfWork.Repository<ReceiptPayment>().AddAsync(newPayment, cancellationToken);

        //                        receiptPermission.PaidAmount += permission.Amount;
        //                        receiptPermission.RemainingAmount = Math.Max(0, receiptPermission.TotalAmount - receiptPermission.PaidAmount);
        //                        receiptPermission.IsPaid = receiptPermission.PaidAmount >= receiptPermission.TotalAmount;

        //                        _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
        //                    }
        //                }
        //            }
        //        }

        //        _unitOfWork.Repository<DispensePermission>().Update(permission);
        //        await _unitOfWork.CompleteAsync(cancellationToken);
        //        await _unitOfWork.CommitTransactionAsync(cancellationToken);

        //        return ApiResponse<string>.Success(AppErrors.Success, "Dispense permission toggled successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        await _unitOfWork.RollbackTransactionAsync(cancellationToken);
        //        _logger.LogError(ex, "Error toggling dispense permission.");
        //        return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        //    }
        //}

        public async Task<ApiResponse<PagedResponse<DispensePermissionResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new DispensePermissionSpecification(searchRequest);
                var permissions = await _unitOfWork.Repository<DispensePermission>().ListAsync(spec, cancellationToken);

                var countSpec = new DispensePermissionSpecification(searchRequest);
                countSpec.DisablePagination();
                var totalCount = await _unitOfWork.Repository<DispensePermission>().CountBySpecAsync(countSpec, cancellationToken);

                var data = permissions.Select(x => new DispensePermissionResponse
                {
                    Id = x.Id,
                    DispensePermissionNumber = x.DispensePermissionNumber,
                    Date = x.Date,
                    Amount = x.Amount,
                    DispenseTo = x.DispenseTo,
                    Notes = x.Notes,
                    TreasuryId = x.TreasuryId,
                    TreasuryName = x.Treasury?.Name,
                    IsDeleted = x.IsDeleted,
                    CostCenterNumber = x.CostCenter?.CostCenterNumber,
                    CostCenterId = x.CostCenterId,
                    AccountNumber = x.Account?.AccountNumber,
                    AccountId = x.AccountId,

                    DailyRestriction = x.DailyRestriction == null ? new() : new PartialDailyRestrictionResponse
                    {
                        Id = x.DailyRestriction.Id,
                        RestrictionNumber = x.DailyRestriction.RestrictionNumber,
                        RestrictionDate = x.DailyRestriction.RestrictionDate,
                        AccountingGuidanceName = x.DailyRestriction.AccountingGuidance.ToString(),
                        Amount = x.Amount,
                        From = x.Account?.NameAR,
                        To = x.Treasury?.Name
                    },

                }).ToList();

                var pagedResponse = new PagedResponse<DispensePermissionResponse>(
                    data,
                    totalCount,
                    searchRequest.PageNumber,
                    searchRequest.PageSize);

                return ApiResponse<PagedResponse<DispensePermissionResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispense permissions");
                return ApiResponse<PagedResponse<DispensePermissionResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<DispensePermissionResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new DispensePermissionSpecification(id);
                var permission = await _unitOfWork.Repository<DispensePermission>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (permission == null)
                    return ApiResponse<DispensePermissionResponse>.Failure(AppErrors.NotFound);

                var response = new DispensePermissionResponse
                {
                    Id = permission.Id,
                    DispensePermissionNumber = permission.DispensePermissionNumber,
                    Date = permission.Date,
                    Amount = permission.Amount,
                    DispenseTo = permission.DispenseTo,
                    Notes = permission.Notes,
                    TreasuryId = permission.TreasuryId,
                    TreasuryName = permission.Treasury?.Name,
                    CostCenterNumber = permission.CostCenter?.CostCenterNumber,
                    CostCenterId = permission.CostCenterId,
                    AccountNumber = permission.Account?.AccountNumber,
                    AccountId = permission.AccountId,
                    DailyRestriction = permission.DailyRestriction == null ? new() : new PartialDailyRestrictionResponse
                    {
                        Id = permission.DailyRestriction.Id,
                        RestrictionNumber = permission.DailyRestriction.RestrictionNumber,
                        RestrictionDate = permission.DailyRestriction.RestrictionDate,
                        AccountingGuidanceName = permission.DailyRestriction.AccountingGuidance.GetArabicValue(),
                        Amount = permission.Amount,
                        From = permission.Account?.NameAR,
                        To = permission.Treasury?.Name
                    },
                    CreatedById = permission.CreatedById,
                    CreatedBy = permission.CreatedBy,
                    CreatedOn = permission.CreatedOn,
                    UpdatedById = permission.UpdatedById,
                    UpdatedBy = permission.UpdatedBy,
                    UpdatedOn = permission.UpdatedOn
                };

                return ApiResponse<DispensePermissionResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispense permission with id {Id}", id);
                return ApiResponse<DispensePermissionResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, DispensePermissionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var permission = await _unitOfWork.Repository<DispensePermission>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.Treasury)
                    .FirstOrDefaultAsync(cancellationToken);

                if (permission is null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                Treasury treasury;
                if (permission.Treasury != null && permission.Treasury.Id == request.TreasuryId)
                {
                    treasury = permission.Treasury;
                }
                else
                {
                    treasury = await _unitOfWork.Repository<Treasury>()
                        .GetByIdAsync(request.TreasuryId, cancellationToken);
                    if (treasury is null)
                        return ApiResponse<string>.Failure(AppErrors.TreasuryNotFound);
                }

                var account = await _unitOfWork.Repository<AccountTree>()
                    .GetByIdAsync(request.AccountId, cancellationToken);
                if (account is null)
                    return ApiResponse<string>.Failure(AppErrors.AccountNotFound);

                var costCenter = await _unitOfWork.Repository<CostCenterTree>()
                    .GetByIdAsync(request.CostCenterId, cancellationToken);
                if (costCenter is null)
                    return ApiResponse<string>.Failure(AppErrors.CostCenterNotFound);

                decimal amountDifference = request.Amount - permission.Amount;


                if (permission.Treasury != null && permission.Treasury.Id != treasury.Id)
                {
                    permission.Treasury.CurrentBalance += permission.Amount;
                    _unitOfWork.Repository<Treasury>().Update(permission.Treasury);
                }


                treasury.CurrentBalance -= request.Amount;
                _unitOfWork.Repository<Treasury>().Update(treasury);


                permission.Date = request.Date;
                permission.CostCenterId = request.CostCenterId;
                permission.DispenseTo = request.DispenseTo;
                permission.AccountId = request.AccountId;
                permission.Notes = request.Notes;
                permission.TreasuryId = request.TreasuryId;
                permission.Amount = request.Amount;
                permission.HasReceiptPermission = request.HasReceiptPermission;
                permission.ReceiptPermissionId = request.ReceiptPermissionId;

                _unitOfWork.Repository<DispensePermission>().Update(permission);

                var treasuryOperation = await _unitOfWork.Repository<TreasuryOperation>()
                    .Query(x => x.DocumentNumber == permission.DispensePermissionNumber && x.TreasuryId == permission.TreasuryId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (treasuryOperation != null)
                {
                    treasuryOperation.Date = request.Date;
                    treasuryOperation.Amount = request.Amount;
                    treasuryOperation.Description = request.Notes;
                    treasuryOperation.TreasuryId = request.TreasuryId;
                    treasuryOperation.ReceivedFrom = request.DispenseTo;
                    treasuryOperation.AccountId = request.AccountId;

                    _unitOfWork.Repository<TreasuryOperation>().Update(treasuryOperation);
                }

                await UpdateTreasuryMovement(permission, amountDifference, cancellationToken);

                if (amountDifference != 0 && permission.ReceiptPermissionId.HasValue && permission.HasReceiptPermission)
                {
                    await UpdateReceiptPayment(permission, amountDifference, cancellationToken);
                }

                if (permission.DailyRestrictionId.HasValue)
                {
                    await UpdateDailyRestriction(permission, request, account, treasury, cancellationToken);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, permission.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error updating dispense permission");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task UpdateTreasuryMovement(DispensePermission permission, decimal amountDifference, CancellationToken cancellationToken)
        {
            var treasuryOperation = await _unitOfWork.Repository<TreasuryOperation>()
                .Query(x => x.DocumentNumber == permission.DispensePermissionNumber && x.TreasuryId == permission.TreasuryId)
                .FirstOrDefaultAsync(cancellationToken);

            if (treasuryOperation != null)
            {
                var lastMovement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.Id == treasuryOperation.TreasuryMovementId && !x.IsClosed)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastMovement != null)
                {
                    if (amountDifference > 0)
                    {
                        lastMovement.TotalDebits += amountDifference;
                        lastMovement.Balance -= amountDifference;
                    }
                    else if (amountDifference < 0)
                    {
                        lastMovement.TotalDebits += amountDifference;
                        lastMovement.Balance -= amountDifference;
                    }

                    _unitOfWork.Repository<TreasuryMovement>().Update(lastMovement);
                }
            }
        }

        private async Task UpdateReceiptPayment(DispensePermission permission, decimal amountDifference, CancellationToken cancellationToken)
        {
            var receiptPermission = await _unitOfWork.Repository<ReceiptPermission>()
                .Query(rp => rp.Id == permission.ReceiptPermissionId.Value)
                .Include(rp => rp.Payments)
                .Include(rp => rp.Items)
                .FirstOrDefaultAsync(cancellationToken);

            if (receiptPermission != null)
            {
                var payment = receiptPermission.Payments
                    .FirstOrDefault(p => p.DocumentNumber == permission.DispensePermissionNumber);

                if (payment != null)
                {
                    if (amountDifference > 0)
                    {
                        payment.Amount += amountDifference;
                        receiptPermission.PaidAmount += amountDifference;
                    }
                    else if (amountDifference < 0)
                    {
                        decimal refundAmount = Math.Abs(amountDifference);
                        if (payment.Amount >= refundAmount)
                        {
                            payment.Amount -= refundAmount;
                            receiptPermission.PaidAmount -= refundAmount;
                        }
                    }

                    var receiptTotal = receiptPermission.Items?.Sum(i => i.TotalPrice) ?? 0m;
                    receiptPermission.RemainingAmount = Math.Max(0, receiptTotal - receiptPermission.PaidAmount);
                    receiptPermission.IsPaid = receiptPermission.PaidAmount >= receiptTotal;

                    if (payment.Amount > 0)
                    {
                        _unitOfWork.Repository<ReceiptPayment>().Update(payment);
                    }

                    _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
                }
            }
        }

        private async Task UpdateDailyRestriction(DispensePermission permission, DispensePermissionRequest request, AccountTree account, Treasury treasury, CancellationToken cancellationToken)
        {
            var restriction = await _unitOfWork.Repository<DailyRestriction>()
                .Query(x => x.Id == permission.DailyRestrictionId.Value)
                .Include(x => x.Details)
                .FirstOrDefaultAsync(cancellationToken);

            if (restriction != null)
            {
                restriction.RestrictionDate = request.Date;
                restriction.Description = request.Notes;
                restriction.DocumentNumber = permission.DispensePermissionNumber;

                foreach (var detail in restriction.Details)
                {
                    if (detail.AccountId == treasury.AccountId || detail.AccountId == request.AccountId)
                    {
                        detail.Debit = detail.Debit > 0 ? request.Amount : 0;
                        detail.Credit = detail.Credit > 0 ? request.Amount : 0;

                        detail.Note = $"صرف {permission.DispensePermissionNumber} - {request.Notes}";
                        detail.From = treasury.Name;
                        detail.To = request.DispenseTo;
                    }
                }

                _unitOfWork.Repository<DailyRestriction>().Update(restriction);
            }
        }

        private async Task<string> GenerateDispenseNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<DispensePermission>()
                .CountAsync(x => x.Date!.Value.Year == year, cancellationToken);

            return $"DI-PN-{year}-{(count + 1):D5}";
        }
    }
}
