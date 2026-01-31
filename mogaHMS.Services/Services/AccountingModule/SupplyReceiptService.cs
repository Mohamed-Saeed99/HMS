using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.AccountingModule.SupplyReceipt;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Services.Specifications;
using mogaHMS.Services.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class SupplyReceiptService(IUnitOfWork unitOfWork,
        ILogger<SupplyReceiptService> logger,
        IDailyRestrictionService dailyRestrictionService) : ISupplyReceiptService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<SupplyReceiptService> _logger = logger;
        private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;

        public async Task<ApiResponse<PartialDailyRestrictionResponse>> CreateSupplyReceiptAsync(
            SupplyReceiptRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var treasury = await _unitOfWork.Repository<Treasury>()
                    .Query(x => x.Id == request.TreasuryId && !x.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);
                if (treasury == null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.NotFound, null);

                var account = await _unitOfWork.Repository<AccountTree>()
                    .Query(x => x.Id == request.AccountId)
                    .FirstOrDefaultAsync(cancellationToken);
                if (account == null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.NotFound, null);

                if (!ValidatorHelper.BeAValidEnum<PaymentType>(request.PaymentType))
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(
                        new ErrorModel("Invalid Payment Type!", AppStatusCode.Failed), null);

                var supplyReceiptNumber = await GenerateSupplyReceiptNumber(cancellationToken);
                var documentNumber = supplyReceiptNumber;
                var supplyReceipt = new SupplyReceipt
                {
                    SupplyReceiptNumber = supplyReceiptNumber,
                    Date = request.Date,
                    ReceivedFrom = request.ReceivedFrom,
                    Amount = request.Amount,
                    Description = request.Description,
                    CostCenterId = request.CostCenterId,
                    TreasuryId = request.TreasuryId,
                    AccountId = request.AccountId,
                    InvoiceId = request.HasInvoice ? request.InvoiceId : null,
                    PaymentType = Enum.Parse<PaymentType>(request.PaymentType)
                };

                await _unitOfWork.Repository<SupplyReceipt>().AddAsync(supplyReceipt, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);



                var lastMovement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.TreasuryId == request.TreasuryId && !x.IsClosed)
                    .OrderByDescending(x => x.Id)
                    .AsTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastMovement == null)
                {
                    lastMovement = new TreasuryMovement
                    {
                        Balance = treasury.CurrentBalance,
                        OpeningBalance = treasury.CurrentBalance,
                        TreasuryId = treasury.Id,
                        TreasuryNumber = treasury.Id,
                        IsClosed = false,
                        OpenedIn = DateTime.UtcNow,
                        TotalCredits = 0,
                        TotalDebits = 0,
                        IsReEnabled = false
                    };
                    await _unitOfWork.Repository<TreasuryMovement>().AddAsync(lastMovement, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                var treasuryOperation = new TreasuryOperation
                {
                    Date = request.Date,
                    Amount = request.Amount,
                    Description = request.Description,
                    TreasuryId = request.TreasuryId,
                    ReceivedFrom = request.ReceivedFrom,
                    TransactionType = TransactionType.Credit,
                    DocumentNumber = documentNumber,
                    AccountId = request.AccountId,
                    TreasuryMovementId = lastMovement.Id,
                };

                lastMovement.TotalCredits += request.Amount;
                lastMovement.Balance += request.Amount;
                treasury.CurrentBalance = lastMovement.Balance;

                _unitOfWork.Repository<TreasuryMovement>().Update(lastMovement);
                _unitOfWork.Repository<Treasury>().Update(treasury);

                await _unitOfWork.Repository<TreasuryOperation>().AddAsync(treasuryOperation, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var dailyRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    DocumentNumber = documentNumber,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Treasury,
                    RestrictionDate = request.Date,
                    Description = request.Description,
                    Details = new List<DailyRestrictionDetail>
                {
                    new DailyRestrictionDetail
                    {
                        AccountId = treasury.AccountId,
                        CostCenterId = request.CostCenterId,
                        Debit = request.Amount,
                        Credit = 0,
                        Note = $"مدين: إيداع نقدي بقيمة {request.Amount:N2} في الخزينة '{treasury.Name}' (إيصال توريد رقم {supplyReceiptNumber}) من {request.ReceivedFrom}",
                        From = request.ReceivedFrom,
                        To = treasury.Name
                    },
                    new DailyRestrictionDetail
                    {
                        AccountId = request.AccountId,
                        CostCenterId = request.CostCenterId,
                        Debit = 0,
                        Credit = request.Amount,
                        Note = $"دائن: توريد نقدي بقيمة {request.Amount:N2} من {request.ReceivedFrom} إلى الخزينة (إيصال رقم {supplyReceiptNumber})",
                        From = request.ReceivedFrom,
                        To = treasury.Name
                    }
                }
                };

                await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                supplyReceipt.DailyRestrictionId = dailyRestriction.Id;
                _unitOfWork.Repository<SupplyReceipt>().Update(supplyReceipt);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var response = new PartialDailyRestrictionResponse
                {
                    Id = supplyReceipt.Id,
                    AccountingGuidanceName = AccountingGuidances.Treasury.ToString(),
                    Amount = request.Amount,
                    From = request.ReceivedFrom,
                    To = treasury.Name,
                    RestrictionDate = dailyRestriction.RestrictionDate,
                    RestrictionNumber = dailyRestriction.RestrictionNumber,
                    Number = supplyReceiptNumber

                };

                return ApiResponse<PartialDailyRestrictionResponse>.Success(AppErrors.AddSuccess, response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "An error occurred in SupplyReceiptService.");
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteSupplyReceiptAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                if (id <= 0)
                    return ApiResponse<string>.Failure(new ErrorModel("Invalid supply receipt id.", AppStatusCode.Failed));

                var supplyReceipt = await _unitOfWork.Repository<SupplyReceipt>()
                    .Query(x => x.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (supplyReceipt == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                bool isDeleting = !supplyReceipt.IsDeleted;
                supplyReceipt.IsDeleted = isDeleting;

                var treasury = await _unitOfWork.Repository<Treasury>()
                    .GetByIdAsync(supplyReceipt.TreasuryId, cancellationToken);

                var treasuryOperation = await _unitOfWork.Repository<TreasuryOperation>()
                    .Query(x => x.DocumentNumber == supplyReceipt.SupplyReceiptNumber && x.TreasuryId == treasury.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                TreasuryMovement lastMovement = null;
                if (treasuryOperation != null)
                {
                    lastMovement = await _unitOfWork.Repository<TreasuryMovement>()
                        .Query(x => x.Id == treasuryOperation.TreasuryMovementId)
                        .FirstOrDefaultAsync(cancellationToken);
                }

                if (lastMovement != null)
                {
                    if (isDeleting)
                    {
                        lastMovement.TotalCredits -= supplyReceipt.Amount;
                        lastMovement.Balance -= supplyReceipt.Amount;
                        treasury.CurrentBalance = lastMovement.Balance;
                    }
                    else
                    {
                        lastMovement.TotalCredits += supplyReceipt.Amount;
                        lastMovement.Balance += supplyReceipt.Amount;
                        treasury.CurrentBalance = lastMovement.Balance;
                    }

                    _unitOfWork.Repository<TreasuryMovement>().Update(lastMovement);
                    _unitOfWork.Repository<Treasury>().Update(treasury);
                }

                if (treasuryOperation != null)
                {
                    treasuryOperation.IsDeleted = isDeleting;
                    _unitOfWork.Repository<TreasuryOperation>().Update(treasuryOperation);
                }

                if (supplyReceipt.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>()
                        .GetByIdAsync(supplyReceipt.DailyRestrictionId.Value, cancellationToken);

                    if (restriction != null)
                    {
                        restriction.IsDeleted = isDeleting;
                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }



                _unitOfWork.Repository<SupplyReceipt>().Update(supplyReceipt);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var message = isDeleting ? "تم حذف إيصال التوريد بنجاح" : "تم استعادة إيصال التوريد بنجاح";
                return ApiResponse<string>.Success(AppErrors.Success, message);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error toggling supply receipt.");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<SupplyReceiptResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            var spec = new SupplyReceiptSpecification(searchRequest);

            var countSpec = new SupplyReceiptSpecification(searchRequest);
            countSpec.DisablePagination(); // Disable pagination for count query

            var totalItems = await _unitOfWork.Repository<SupplyReceipt>().CountBySpecAsync(countSpec, cancellationToken);

            var supplyReceipts = await _unitOfWork.Repository<SupplyReceipt>()
                .ListAsync(spec, cancellationToken);

            var supplyReceiptResponses = supplyReceipts.Select(sr => new SupplyReceiptResponse
            {
                Id = sr.Id,
                SupplyReceiptNumber = sr.SupplyReceiptNumber,
                Date = sr.Date,
                ReceivedFrom = sr.ReceivedFrom,
                Amount = sr.Amount,
                Description = sr.Description,
                CostCenterId = sr.CostCenterId,
                CostCenterName = sr.CostCenter?.NameAR,
                TreasuryId = sr.TreasuryId,
                TreasuryName = sr.Treasury?.Name,
                IsDeleted = sr.IsDeleted,
                AccountId = sr.AccountId,
                AccountNumber = sr.Account?.AccountNumber,
                PaymentType = sr.PaymentType,
                DailyRestriction = sr.DailyRestriction != null ? new PartialDailyRestrictionResponse
                {
                    Id = sr.DailyRestriction.Id,
                    RestrictionNumber = sr.DailyRestriction.RestrictionNumber,
                    RestrictionDate = sr.DailyRestriction.RestrictionDate,
                    AccountingGuidanceName = sr.DailyRestriction.AccountingGuidance.ToString(),
                    From = sr.Treasury?.Name,
                    To = sr.Account?.NameAR,
                    Amount = sr.Amount
                } : new(),


            }).ToList();
            var pagedResponse = new PagedResponse<SupplyReceiptResponse>(supplyReceiptResponses, totalItems, searchRequest.PageNumber, searchRequest.PageSize    
);

            return ApiResponse<PagedResponse<SupplyReceiptResponse>>.Success(AppErrors.Success, pagedResponse);
        }

        public async Task<ApiResponse<SupplyReceiptResponse>> GetSupplyReceiptByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var spec = new SupplyReceiptSpecification(id);

            var supplyReceipt = await _unitOfWork.Repository<SupplyReceipt>()
                .GetEntityWithSpecAsync(spec, cancellationToken);

            if (supplyReceipt == null)
                return ApiResponse<SupplyReceiptResponse>.Failure(AppErrors.NotFound, null);

            var response = new SupplyReceiptResponse
            {
                Id = supplyReceipt.Id,
                SupplyReceiptNumber = supplyReceipt.SupplyReceiptNumber,

                Date = supplyReceipt.Date,
                ReceivedFrom = supplyReceipt.ReceivedFrom,

                AccountNumber = supplyReceipt.Account?.AccountNumber ?? "",
                AccountId = supplyReceipt.Account?.Id ?? 0,

                Amount = supplyReceipt.Amount,
                Description = supplyReceipt.Description,
                CostCenterId = supplyReceipt.CostCenterId,
                TreasuryId = supplyReceipt.TreasuryId,

                CostCenterName = supplyReceipt.CostCenter?.NameAR ?? supplyReceipt.CostCenter?.NameEN ?? "",
                TreasuryName = supplyReceipt.Treasury?.Name ?? "",

                CreatedBy = supplyReceipt.CreatedBy,
                CreatedOn = supplyReceipt.CreatedOn,
                UpdatedBy = supplyReceipt.UpdatedBy,
                UpdatedOn = supplyReceipt.UpdatedOn,
                CreatedById = supplyReceipt.CreatedById,
                UpdatedById = supplyReceipt.UpdatedById,

                DailyRestriction = new PartialDailyRestrictionResponse
                {
                    Id = supplyReceipt.DailyRestriction?.Id ?? 0,
                    RestrictionNumber = supplyReceipt.DailyRestriction?.RestrictionNumber ?? string.Empty,
                    RestrictionDate = supplyReceipt.DailyRestriction?.RestrictionDate ?? DateTime.MinValue,
                    AccountingGuidanceName = supplyReceipt.DailyRestriction?.AccountingGuidance.GetArabicValue(),
                    Amount = supplyReceipt.Amount,
                    From = supplyReceipt.Treasury?.Name ?? "",
                    To = supplyReceipt.Account?.NameAR ?? ""
                },

                PaymentType = supplyReceipt.PaymentType,
            };


            return ApiResponse<SupplyReceiptResponse>.Success(AppErrors.Success, response);
        }

        public async Task<ApiResponse<string>> UpdateSupplyReceiptAsync(int id, SupplyReceiptRequest request, CancellationToken cancellationToken = default)
        {
            try
            {

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var supplyReceipt = await _unitOfWork.Repository<SupplyReceipt>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.Treasury)
                    .FirstOrDefaultAsync(cancellationToken);

                if (supplyReceipt == null)
                {
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                }
                var treasury = await _unitOfWork.Repository<Treasury>()
                    .Query(x => x.Id == request.TreasuryId && !x.IsDeleted)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                if (treasury == null)
                {
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                }

                var account = await _unitOfWork.Repository<AccountTree>()
                    .Query(x => x.Id == request.AccountId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (account == null)
                {
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                }

                if (!ValidatorHelper.BeAValidEnum<PaymentType>(request.PaymentType))
                {
                    return ApiResponse<string>.Failure(new ErrorModel("Invalid Payment Type!", AppStatusCode.Failed));
                }

                decimal amountDifference = request.Amount - supplyReceipt.Amount;

                if (supplyReceipt.Treasury != null)
                {
                    supplyReceipt.Treasury.CurrentBalance -= supplyReceipt.Amount;
                    _unitOfWork.Repository<Treasury>().Update(supplyReceipt.Treasury);
                }

                if (supplyReceipt.TreasuryId != treasury.Id)
                {
                    treasury.CurrentBalance += request.Amount;
                    _unitOfWork.Repository<Treasury>().Update(treasury);
                }
                else
                {
                    supplyReceipt.Treasury.CurrentBalance += request.Amount;
                }

                supplyReceipt.Date = request.Date;
                supplyReceipt.ReceivedFrom = request.ReceivedFrom;
                supplyReceipt.AccountId = request.AccountId;
                supplyReceipt.Amount = request.Amount;
                supplyReceipt.Description = request.Description;
                supplyReceipt.CostCenterId = request.CostCenterId;
                supplyReceipt.TreasuryId = request.TreasuryId;
                supplyReceipt.PaymentType = Enum.Parse<PaymentType>(request.PaymentType);
                supplyReceipt.InvoiceId = request.HasInvoice ? request.InvoiceId : null;
                supplyReceipt.PaymentType = supplyReceipt.PaymentType;

                _unitOfWork.Repository<SupplyReceipt>().Update(supplyReceipt);

                await UpdateTreasuryMovement(supplyReceipt, amountDifference, cancellationToken);

                if (amountDifference != 0 && supplyReceipt.InvoiceId.HasValue)
                {
                    await UpdateInvoicePayment(supplyReceipt, amountDifference, cancellationToken);
                }

                if (supplyReceipt.DailyRestrictionId.HasValue)
                {
                    await UpdateDailyRestriction(supplyReceipt, request, account, treasury, cancellationToken);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, supplyReceipt.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }



        private async Task UpdateTreasuryMovement(SupplyReceipt supplyReceipt, decimal amountDifference, CancellationToken cancellationToken)
        {
            var treasuryOperation = await _unitOfWork.Repository<TreasuryOperation>()
                .Query(x => x.DocumentNumber == supplyReceipt.SupplyReceiptNumber && x.TreasuryId == supplyReceipt.TreasuryId)
                .FirstOrDefaultAsync(cancellationToken);

            if (treasuryOperation != null)
            {
                treasuryOperation.Date = supplyReceipt.Date;
                treasuryOperation.Amount = supplyReceipt.Amount;
                treasuryOperation.Description = supplyReceipt.Description;
                treasuryOperation.ReceivedFrom = supplyReceipt.ReceivedFrom;
                treasuryOperation.AccountId = supplyReceipt.AccountId;

                _unitOfWork.Repository<TreasuryOperation>().Update(treasuryOperation);

                var lastMovement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.Id == treasuryOperation.TreasuryMovementId && !x.IsClosed)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastMovement != null)
                {
                    if (amountDifference > 0)
                    {
                        lastMovement.TotalCredits += amountDifference;
                        lastMovement.Balance += amountDifference;
                    }
                    else if (amountDifference < 0)
                    {
                        lastMovement.TotalCredits += amountDifference;
                        lastMovement.Balance += amountDifference;
                    }

                    _unitOfWork.Repository<TreasuryMovement>().Update(lastMovement);
                }
            }
        }

        private async Task UpdateInvoicePayment(SupplyReceipt supplyReceipt, decimal amountDifference, CancellationToken cancellationToken)
        {
            var invoice = await _unitOfWork.Repository<Invoice>()
                .Query(x => x.Id == supplyReceipt.InvoiceId.Value)
                .FirstOrDefaultAsync(cancellationToken);

   
        }

        private async Task UpdateDailyRestriction(SupplyReceipt supplyReceipt, SupplyReceiptRequest request, AccountTree account, Treasury treasury, CancellationToken cancellationToken)
        {
            var restriction = await _unitOfWork.Repository<DailyRestriction>()
                .Query(x => x.Id == supplyReceipt.DailyRestrictionId.Value)
                .Include(x => x.Details)
                .FirstOrDefaultAsync(cancellationToken);

            if (restriction != null)
            {
                restriction.RestrictionDate = request.Date;
                restriction.Description = request.Description;
                restriction.DocumentNumber = supplyReceipt.SupplyReceiptNumber;

                foreach (var detail in restriction.Details)
                {
                    if (detail.AccountId == treasury.AccountId || detail.AccountId == request.AccountId)
                    {
                        detail.Debit = detail.Debit > 0 ? request.Amount : 0;
                        detail.Credit = detail.Credit > 0 ? request.Amount : 0;

                        detail.Note = $"توريد {supplyReceipt.SupplyReceiptNumber} - {request.Description}";
                        detail.From = account.NameAR;
                        detail.To = treasury.Name;
                    }
                }

                _unitOfWork.Repository<DailyRestriction>().Update(restriction);
            }
        }

        private async Task<string> GenerateSupplyReceiptNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<SupplyReceipt>()
                .CountAsync(x => x.Date!.Value.Year == year, cancellationToken);
            return $"SU-RT-{year}-{(count + 1):D5}";
        }
    }
}
