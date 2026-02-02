using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.FiscalYears;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.AccountingModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule;

public class FiscalYearService(IUnitOfWork unitOfWork, ILogger<FiscalYearService> logger, IDailyRestrictionService dailyRestrictionService
) : IFiscalYearService
{

    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
    private readonly ILogger<FiscalYearService> _logger = logger;


    public async Task<ApiResponse<string>> CreateAsync(FiscalYearRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var overlap = await _unitOfWork.Repository<FiscalYear>()
                .Query(x => !x.IsDeleted &&
                    (x.StartDate <= request.EndDate && x.EndDate >= request.StartDate))
                .AnyAsync(cancellationToken);

            if (overlap)
                return ApiResponse<string>.Failure(new ErrorModel("يوجد سنة مالية متداخلة مع الفترة المحددة.", AppStatusCode.Conflict));

            var entity = new FiscalYear
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
            };

            await _unitOfWork.Repository<FiscalYear>().AddAsync(entity, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess, entity.Id.ToString());
        }
        catch
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> CloseLatestFiscalYearAsync(CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {

            var fy = await _unitOfWork.Repository<FiscalYear>()
                .Query(x => !x.IsDeleted && x.Status == FiscalYearStatus.Open)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (fy == null)
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "No open fiscal year.");

            var fyStart = fy.StartDate.ToDateTime(TimeOnly.MinValue);
            var fyEnd = fy.EndDate.ToDateTime(TimeOnly.MaxValue);

            var alreadyClosed = await _unitOfWork.Repository<DailyRestriction>().AnyAsync(x =>
                !x.IsDeleted &&
                x.AccountingGuidance == AccountingGuidances.ClosingEntry &&
                x.RestrictionDate >= fyStart &&
                x.RestrictionDate <= fyEnd,cancellationToken);

            if (alreadyClosed)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed,"Fiscal year already closed.");
            }

            var hasBlockingCashOps = await _unitOfWork.Repository<TreasuryOperation>()
                .Query(op =>
                    !op.IsDeleted &&
                    op.TreasuryMovementId != null &&
                    !op.TreasuryMovement!.IsClosed &&
                    op.TreasuryMovement.OpenedIn >= fyStart &&
                    op.TreasuryMovement.OpenedIn <= fyEnd).AnyAsync(cancellationToken);

            if (hasBlockingCashOps)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "لا يمكن إقفال السنة المالية لوجود خزنة مفتوحة بها عمليات");
            }


            var unpostedEntries = await _unitOfWork.Repository<DailyRestriction>().Query(x =>
                !x.IsDeleted &&
                !x.IsPosted &&
                x.RestrictionDate >= fyStart &&
                x.RestrictionDate <= fyEnd).ToListAsync(cancellationToken);

            if (unpostedEntries.Any())
            {
                foreach (var entry in unpostedEntries)
                {
                    entry.IsPosted = true;
                    entry.PostedDate = DateTime.UtcNow;

                    _unitOfWork.Repository<DailyRestriction>().Update(entry);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                _logger.LogInformation( "Auto-posted {Count} unposted journal entries during fiscal year closing", unpostedEntries.Count);
            }

            var accounts = await _unitOfWork.Repository<AccountTree>().Query(x => !x.IsDeleted && x.AllowPosting).ToListAsync(cancellationToken);

            var revenues = accounts.Where(x => x.AccountNumber.StartsWith("4")).ToList();
            var expenses = accounts.Where(x => x.AccountNumber.StartsWith("5")).ToList();
            var plAccount = accounts.FirstOrDefault(x => x.AccountNumber == "303");

            if (plAccount == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(
                    AppErrors.TransactionFailed,
                    "حساب صافي ربح / خسارة السنة (303) غير موجود أو غير مفعل");
            }

            var allAccounts = accounts;

            var details = new List<DailyRestrictionDetail>();
            decimal netProfit = 0;

            foreach (var acc in revenues)
            {
                var bal = await GetLeafAccountBalanceAsync( acc.Id, fyStart, fyEnd);
                if (bal == 0) continue;

                details.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = Math.Abs(bal),
                    Credit = 0,
                    Note = $"إغلاق الإيراد {acc.NameAR}"
                });

                netProfit += Math.Abs(bal);
            }

            foreach (var acc in expenses)
            {
                var bal = await GetLeafAccountBalanceAsync(acc.Id, fyStart, fyEnd);
                if (bal == 0) continue;

                details.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = 0,
                    Credit = Math.Abs(bal),
                    Note = $"إغلاق المصروف {acc.NameAR}"
                });

                netProfit -= Math.Abs(bal);
            }

            var closingEntry = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(),
                RestrictionDate = fyEnd,
                PostedDate = fyEnd,
                IsPosted = true,
                AccountingGuidance = AccountingGuidances.ClosingEntry,
                RestrictionType = RestrictionTypes.CompoundEntry,
                Description = "قيد إغلاق السنة المالية",
                Details = details
            };
            var dr = details.Sum(x => x.Debit);
            var cr = details.Sum(x => x.Credit);

            if (dr != cr)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(
                    AppErrors.TransactionFailed,
                    $"Closing entry not balanced: DR={dr}, CR={cr}");
            }

            if (dr == 0 || cr == 0)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(
                    AppErrors.TransactionFailed,
                    $"Closing entries are zero");
            }

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(closingEntry, cancellationToken);

            fy.Status = FiscalYearStatus.Close;
            _unitOfWork.Repository<FiscalYear>().Update(fy);

            var nextFiscalYear = new FiscalYear
            {
                StartDate = fy.EndDate.AddDays(1),
                EndDate = fy.EndDate.AddYears(1),
                Status = FiscalYearStatus.Open
            };

            await _unitOfWork.Repository<FiscalYear>().AddAsync(nextFiscalYear, cancellationToken);
            var openingDetails = new List<DailyRestrictionDetail>();

            var openingAccounts = accounts
                .Where(x =>
                    x.AllowPosting &&
                    !x.AccountNumber.StartsWith("4") &&
                    !x.AccountNumber.StartsWith("5"))
                .ToList();

            foreach (var acc in openingAccounts)
            {
                var bal = await GetLeafAccountBalanceAsync(acc.Id, fyStart, fyEnd);
                if (bal == 0) continue;

                openingDetails.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = bal > 0 ? bal : 0,
                    Credit = bal < 0 ? Math.Abs(bal) : 0,
                    Note = $"رصيد افتتاحي {acc.NameAR}"
                });
            }
            var openingDr = openingDetails.Sum(x => x.Debit ?? 0);
            var openingCr = openingDetails.Sum(x => x.Credit ?? 0);

            if (openingDr != openingCr)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(
                    AppErrors.TransactionFailed,
                    $"Opening entry not balanced: DR={openingDr}, CR={openingCr}");
            }
            var openingEntry = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(),
                RestrictionDate = nextFiscalYear.StartDate.ToDateTime(TimeOnly.MinValue),
                PostedDate = nextFiscalYear.StartDate.ToDateTime(TimeOnly.MinValue),
                IsPosted = true,
                AccountingGuidance = AccountingGuidances.OpeningEntry,
                RestrictionType = RestrictionTypes.CompoundEntry,
                Description = "قيد افتتاح السنة المالية",
                Details = openingDetails
            };

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(openingEntry, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success, "Fiscal year closed successfully.");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Fiscal year closing failed");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "Closing failed.");
        }
    }

    private async Task<decimal> GetLeafAccountBalanceAsync(int accountId, DateTime fyStart, DateTime fyEnd)
    {
        var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
            .Query(x => x.AccountId == accountId)
            .Include(x => x.DailyRestriction)
            .Where(x =>
                x.DailyRestriction.IsPosted &&
                x.DailyRestriction.RestrictionDate >= fyStart &&
                x.DailyRestriction.RestrictionDate <= fyEnd &&
                !x.DailyRestriction.IsDeleted)
            .ToListAsync();

        return details.Sum(x => (x.Debit ?? 0) - (x.Credit ?? 0));
    }

}
