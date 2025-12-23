using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.Treasury;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class TreasuryService(IUnitOfWork unitOfWork, ILogger<TreasuryService> logger) : ITreasuryService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<TreasuryService> _logger = logger;

        public async Task<ApiResponse<string>> CreateTreasuryAsync(TreasuryRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var account = await _unitOfWork.Repository<AccountTree>().GetByIdAsync(request.AccountId, cancellationToken);
                if (request.AccountId <= 0)
                {
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "يجب تحديد حساب الخزنة من شجرة الحسابات");
                }
                if (account == null || account.IsDeleted)
                {
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "الحساب المحدد غير موجود في شجرة الحسابات");
                }

                var existingTreasury = await _unitOfWork.Repository<Treasury>()
                    .AnyAsync(x => x.AccountId == request.AccountId ||
                                  (x.Name == request.Name),
                             cancellationToken);

                if (existingTreasury)
                    return ApiResponse<string>.Failure(AppErrors.AlreadyExists);

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var treasury = new Treasury
                {
                    AccountId = account.Id,
                    Name = request.Name,
                    Currency = request.Currency,
                    OpeningBalance = request.OpeningBalance,
                    CurrentBalance = request.OpeningBalance,
                };

                await _unitOfWork.Repository<Treasury>().AddAsync(treasury, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var movement = new TreasuryMovement
                {
                    Balance = request.OpeningBalance,
                    OpeningBalance = request.OpeningBalance,
                    TreasuryId = treasury.Id,
                    TreasuryNumber = 1,
                    IsClosed = false,
                    OpenedIn = DateTime.UtcNow,
                    IsReEnabled = false,
                    ClosedIn = null,
                    TotalCredits = 0,
                    TotalDebits = 0,
                };

                await _unitOfWork.Repository<TreasuryMovement>().AddAsync(movement, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);


                return ApiResponse<string>.Success(AppErrors.AddSuccess, treasury.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError($"An Error while adding Treasury: {ex}");

                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, ex.Message);
            }
        }

        public async Task<ApiResponse<string>> DeleteTreasuryAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var treasury = await _unitOfWork.Repository<Treasury>().GetByIdAsync(id, cancellationToken);

                if (treasury == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                treasury.IsDeleted = !treasury.IsDeleted;

                _unitOfWork.Repository<Treasury>().Update(treasury);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError($"An Error while deleting treasury {ex}");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<TreasuryResponse>>> GetTreasuriesAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new TreasurySpecification(searchRequest);

                var countSpec = new TreasurySpecification(searchRequest);
                countSpec.DisablePagination();

                var totalCount = await _unitOfWork.Repository<Treasury>().CountBySpecAsync(countSpec, cancellationToken);

                var treasuries = await _unitOfWork.Repository<Treasury>().ListAsync(spec, cancellationToken);

                var treasuryResponses = treasuries.Select(treasury => new TreasuryResponse
                {
                    Id = treasury.Id,
                    Name = treasury.Name,
                    BranchId = treasury.BranchId,
                    BranchName = treasury.Branch?.Name,
                    Currency = treasury.Currency,
                    OpeningBalance = treasury.OpeningBalance,
                    IsDeleted = treasury.IsDeleted,

                });

                var pagedResponse = new PagedResponse<TreasuryResponse>(
                    treasuryResponses,
                    totalCount,
                    searchRequest.PageNumber,
                    searchRequest.PageSize);

                return ApiResponse<PagedResponse<TreasuryResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error occurred while getting treasuries: {ex}");
                return ApiResponse<PagedResponse<TreasuryResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<TreasuryResponse>> GetTreasuryByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var treasury = await _unitOfWork.Repository<Treasury>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.Branch)
                    .Include(x => x.CreatedBy)
                    .Include(x => x.UpdatedBy)
                    .FirstOrDefaultAsync(cancellationToken);

                if (treasury == null)
                    return ApiResponse<TreasuryResponse>.Failure(AppErrors.NotFound);

                var response = new TreasuryResponse
                {
                    Id = treasury.Id,
                    Name = treasury.Name,
                    BranchId = treasury?.BranchId,
                    BranchName = treasury?.Branch?.Name,
                    Currency = treasury.Currency,
                    OpeningBalance = treasury.OpeningBalance,
                    AccountId = treasury.AccountId,
                    CreatedBy = treasury.CreatedBy,
                    CreatedOn = treasury.CreatedOn,
                    UpdatedBy = treasury.UpdatedBy,
                    UpdatedOn = treasury.UpdatedOn
                };

                return ApiResponse<TreasuryResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                return ApiResponse<TreasuryResponse>.Failure(AppErrors.TransactionFailed);
            }

        }
        public async Task<ApiResponse<string>> UpdateTreasuryAsync(int id, TreasuryRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var treasury = await _unitOfWork.Repository<Treasury>().GetByIdAsync(id, cancellationToken);

                if (treasury == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var isExist = await _unitOfWork.Repository<Treasury>()
                    .AnyAsync(x => x.Id != id &&
                        (x.AccountId == request.AccountId ||
                        (x.Name == request.Name)),
                        cancellationToken);

                if (isExist)
                    return ApiResponse<string>.Failure(AppErrors.AlreadyExists);

                treasury.AccountId = request.AccountId;
                treasury.Name = request.Name;
                //treasury.BranchId = request.BranchId;
                treasury.Currency = request.Currency;
                treasury.OpeningBalance = request.OpeningBalance;
                treasury.AccountId = request.AccountId;
                _unitOfWork.Repository<Treasury>().Update(treasury);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError($"An Error while updating treasury {ex}");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DisableTreasuryMovementAsync(
            int id,
            DateTime closeInDate,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var treasury = await _unitOfWork.Repository<Treasury>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.Branch)
                    .FirstOrDefaultAsync(cancellationToken);

                if (treasury == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound, "الخزينة غير موجودة");

                var currentMovement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.TreasuryId == id && !x.IsDeleted && !x.IsClosed)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (currentMovement == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound, "لا يوجد حركة مفتوحة لهذه الخزينة");

                var operations = await _unitOfWork.Repository<TreasuryOperation>()
                    .Query(t => t.TreasuryMovementId == currentMovement.Id && !t.IsDeleted)
                    .ToListAsync(cancellationToken);

                var totalCredits = operations
                    .Where(t => t.TransactionType == TransactionType.Credit)
                    .Sum(t => t.Amount);

                var totalDebits = operations
                    .Where(t => t.TransactionType == TransactionType.Debit)
                    .Sum(t => t.Amount);

                var closingBalance = currentMovement.OpeningBalance + totalCredits - totalDebits;

                currentMovement.TotalCredits = totalCredits;
                currentMovement.TotalDebits = totalDebits;
                currentMovement.Balance = closingBalance;
                currentMovement.ClosedIn = closeInDate;
                currentMovement.IsClosed = true;

                _unitOfWork.Repository<TreasuryMovement>().Update(currentMovement);

                treasury.CurrentBalance = closingBalance;
                _unitOfWork.Repository<Treasury>().Update(treasury);

                var lastTreasuryNumber = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.TreasuryId == treasury.Id)
                    .OrderByDescending(x => x.TreasuryNumber)
                    .Select(x => x.TreasuryNumber)
                    .FirstOrDefaultAsync(cancellationToken);

                var nextTreasuryNumber = lastTreasuryNumber + 1;

                var newMovement = new TreasuryMovement
                {
                    TreasuryId = treasury.Id,
                    TreasuryNumber = nextTreasuryNumber,
                    OpenedIn = closeInDate.AddDays(1),
                    OpeningBalance = closingBalance,
                    TotalCredits = 0,
                    TotalDebits = 0,
                    Balance = closingBalance,
                    IsClosed = false
                };

                await _unitOfWork.Repository<TreasuryMovement>().AddAsync(newMovement, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, "تم إغلاق حركة الخزينة بنجاح وفتح حركة جديدة.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error occurred while disabling treasury movement: {ex}");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "حدث خطأ أثناء إغلاق حركة الخزينة.");
            }
        }

        public async Task<ApiResponse<string>> EnableTreasuryMovementAsync(int treasuryMovementId, CancellationToken cancellationToken = default)
        {
            try
            {
                var movement = await _unitOfWork.Repository<TreasuryMovement>()
                    .GetByIdAsync(treasuryMovementId, cancellationToken);

                if (movement == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                movement.IsClosed = false;
                movement.IsReEnabled = true;

                _unitOfWork.Repository<TreasuryMovement>().Update(movement);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<TreasuryMovementResponse>>> GetAllMovementsAsync(CancellationToken cancellationToken = default)
        {

            var movements = _unitOfWork.Repository<TreasuryMovement>()
                .Query(x => !x.IsDeleted)
                .Include(x => x.Treasury)
                .AsQueryable();

            var totalCount = await movements.CountAsync(cancellationToken: cancellationToken);

            var response = await movements.Select(mov => new TreasuryMovementResponse
            {
                Id = mov.Id,
                TreasuryNumber = mov.TreasuryNumber,
                ClosedIn = mov.ClosedIn,
                OpenedIn = mov.OpenedIn,
                TreasuryId = mov.TreasuryId,
                TreasuryName = mov.Treasury.Name,
                IsClosed = mov.IsClosed,
                

            }).ToListAsync(cancellationToken);

            var pagedResponse = new PagedResponse<TreasuryMovementResponse>(response, totalCount, 1, totalCount);

            return ApiResponse<PagedResponse<TreasuryMovementResponse>>.Success(AppErrors.Success, pagedResponse);
        }

        public async Task<ApiResponse<List<TreasuryMovementResponse>>> GetDisabledTreasuriesMovementsAsync(CancellationToken cancellationToken = default)
        {
            var treasuries = await _unitOfWork.Repository<TreasuryMovement>()
               .Query(x => !x.IsDeleted && x.IsClosed)
               .Include(x => x.Treasury)
               .Select(x => new TreasuryMovementResponse
               {
                   Id = x.Id,
                   ClosedIn = x.ClosedIn,
                   OpenedIn = x.OpenedIn,
                   TreasuryId = x.TreasuryId,
                   TreasuryName = x.Treasury.Name,
                   IsClosed = x.IsClosed
               })
               .ToListAsync(cancellationToken);

            return ApiResponse<List<TreasuryMovementResponse>>.Success(AppErrors.Success, treasuries);
        }

        public async Task<ApiResponse<List<TreasuryMovementResponse>>> GetEnabledTreasuriesMovementsAsync(CancellationToken cancellationToken = default)
        {
            var treasuries = await _unitOfWork.Repository<TreasuryMovement>()
                .Query(x => !x.IsDeleted && !x.IsClosed)
                .Include(x => x.Treasury)
                .Select(x => new TreasuryMovementResponse
                {
                    Id = x.Id,
                    ClosedIn = x.ClosedIn,
                    OpenedIn = x.OpenedIn,
                    TreasuryId = x.TreasuryId,
                    TreasuryName = x.Treasury.Name,
                    IsClosed = x.IsClosed,
                    IsReEnabled = true,
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<List<TreasuryMovementResponse>>.Success(AppErrors.Success, treasuries);
        }

        public async Task<ApiResponse<TreasuryMovementResponse>> GetTreasuryMovementByIdAsyncV1(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var movement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.Treasury)
                    .Include(x => x.CreatedBy)
                    .Include(x => x.UpdatedBy)
                    .FirstOrDefaultAsync(cancellationToken);

                if (movement == null)
                    return ApiResponse<TreasuryMovementResponse>.Failure(AppErrors.NotFound);

                // Get all operations for this treasury movement
                var operations = await _unitOfWork.Repository<TreasuryOperation>()
                    .Query(x => x.TreasuryMovementId == id && !x.IsDeleted)
                    .ToListAsync(cancellationToken);

                var fromDate = movement.OpenedIn;
                var toDate = movement.ClosedIn ?? movement.OpenedIn;

                // Get previous movement (full entity) if exists
                var prevMovement = await _unitOfWork.Repository<TreasuryMovement>()
                    .Query(t => t.TreasuryId == movement.TreasuryId && !t.IsDeleted && t.Id < movement.Id)
                    .OrderByDescending(t => t.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                // If there is a previous movement use its Balance, otherwise
                // for the first movement the "previous balance" should be the OpeningBalance of current movement
                decimal previousBalance = prevMovement != null ? prevMovement.Balance : movement.OpeningBalance;

                // Receipts (Credits)
                var receipts = operations
                    .Where(t => t.TransactionType == TransactionType.Credit)
                    .Select(t => new TreasuryTransactionRow
                    {
                        Value = t.Amount
                    }).ToList();

                // Payments (Debits)
                var payments = operations
                    .Where(t => t.TransactionType == TransactionType.Debit)
                    .Select(t => new TreasuryTransactionRow
                    {
                        Value = t.Amount
                    }).ToList();

                var totalReceipts = receipts.Sum(x => x.Value);
                var totalPayments = payments.Sum(x => x.Value);
                var closingBalance = previousBalance + totalReceipts - totalPayments;

                var response = new TreasuryMovementResponse
                {
                    Id = movement.Id,
                    TreasuryId = movement.TreasuryId,
                    TreasuryName = movement.Treasury.Name,
                    TreasuryNumber = movement.TreasuryNumber,
                    OpeningBalance = movement.OpeningBalance,
                    OpenedIn = movement.OpenedIn,
                    ClosedIn = movement.ClosedIn,
                    IsClosed = movement.IsClosed,
                    TotalCredits = totalReceipts,
                    TotalDebits = totalPayments,
                    Balance = movement.Balance,
                    ClosingBalance = closingBalance,
                    PreviousBalance = previousBalance,
                    Transactions = operations.Select(t => new TransactionDetail
                    {
                        DocumentId = t.DocumentNumber,
                        Date = t.Date,
                        Description = t.Description ?? string.Empty,
                        ReceivedFrom = t.ReceivedFrom ?? string.Empty,
                        Credit = t.TransactionType == TransactionType.Credit ? t.Amount : 0,
                        Debit = t.TransactionType == TransactionType.Debit ? t.Amount : 0,
                        AccountId = t.AccountId,
                    }).ToList()
                };

                return ApiResponse<TreasuryMovementResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                _logger.LogError($"An Error while getting treasury movement by id {id}");
                return ApiResponse<TreasuryMovementResponse>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<string>> ReDisableTreasuryMovementAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var movement = await _unitOfWork.Repository<TreasuryMovement>()
                    .GetByIdAsync(id, cancellationToken);

                if (movement == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                movement.IsClosed = true;

                _unitOfWork.Repository<TreasuryMovement>().Update(movement);
                await _unitOfWork.CompleteAsync(cancellationToken);
                return ApiResponse<string>.Success(AppErrors.TransactionFailed);
            }
            catch (Exception)
            {
                _logger.LogError($"An Error occurred while re-disabling treasury movement for id {id}");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> AssignTreasuryToStaffAsync(int staffId, int treasuryId, CancellationToken cancellationToken)
        {
            try
            {
                var staffTreasury = new StaffTreasury
                {
                    StaffId = staffId,
                    TreasuryId = treasuryId
                };

                await _unitOfWork.Repository<StaffTreasury>().AddAsync(staffTreasury, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<TreasuryTransactionResponse>> GetTreasuryTransactionsAsync(int treasuryId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var transactionsQuery = _unitOfWork.Repository<TreasuryOperation>()
                    .Query(t => t.TreasuryId == treasuryId && !t.IsDeleted);

                var previousBalance = await transactionsQuery
                    .Where(t => t.Date < fromDate)
                    .SumAsync(t => t.TransactionType == TransactionType.Credit ? t.Amount : -t.Amount, cancellationToken);

                var periodTransactions = await transactionsQuery
                    .Where(t => t.Date >= fromDate && t.Date <= toDate)
                    .OrderBy(t => t.Date)
                    .ThenBy(t => t.DocumentNumber)
                    .ToListAsync(cancellationToken);

                if (!periodTransactions.Any())
                    return ApiResponse<TreasuryTransactionResponse>.Failure(AppErrors.NotFound);

                var totalCredits = periodTransactions
                    .Where(t => t.TransactionType == TransactionType.Credit)
                    .Sum(t => t.Amount);

                var totalDebits = periodTransactions
                    .Where(t => t.TransactionType == TransactionType.Debit)
                    .Sum(t => t.Amount);

                var currentBalance = previousBalance + (totalCredits - totalDebits);

                var response = new TreasuryTransactionResponse
                {
                    TreasuryId = treasuryId,
                    FromDate = fromDate,
                    ToDate = toDate,
                    PreviousBalance = previousBalance,
                    TotalCredits = totalCredits,
                    TotalDebits = totalDebits,
                    CurrentBalance = currentBalance,
                    Transactions = periodTransactions.Select(t => new TransactionDetail
                    {
                        DocumentId = t.DocumentNumber,
                        Date = t.Date,
                        Description = t.Description ?? string.Empty,
                        ReceivedFrom = t.ReceivedFrom ?? string.Empty,
                        Credit = t.TransactionType == TransactionType.Credit ? t.Amount : 0,
                        Debit = t.TransactionType == TransactionType.Debit ? t.Amount : 0,
                        AccountId = t.AccountId,
                    }).ToList()
                };

                return ApiResponse<TreasuryTransactionResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                _logger.LogError($"An Error occurred while getting treasury transactions for treasuryId {treasuryId}");
                return ApiResponse<TreasuryTransactionResponse>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
