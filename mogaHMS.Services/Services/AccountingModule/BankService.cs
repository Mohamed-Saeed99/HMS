using mogaHMS.Domain.Contracts.AccountingModule.Bank;
using mogaHMS.Domain.Interfaces.AccountingModule;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class BankService(IUnitOfWork unitOfWork) : IBankService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ApiResponse<string>> CreateAsync(BankRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    return ApiResponse<string>.Failure(new ErrorModel("اسم البنك مطلوب", AppStatusCode.Failed));

                if (string.IsNullOrWhiteSpace(request.Currency))
                    return ApiResponse<string>.Failure(new ErrorModel("العملة مطلوبة", AppStatusCode.Failed));

                if (request.AccountId <= 0)
                    return ApiResponse<string>.Failure(new ErrorModel("يجب تحديد حساب البنك من شجرة الحسابات", AppStatusCode.Failed));

                var account = await _unitOfWork.Repository<AccountTree>()
                    .GetByIdAsync(request.AccountId, cancellationToken);

                if (account == null || account.IsDeleted)
                    return ApiResponse<string>.Failure(new ErrorModel("الحساب المحدد غير موجود في شجرة الحسابات", AppStatusCode.NotFound));

                var exists = await _unitOfWork.Repository<Bank>()
                    .AnyAsync(x => x.Name.Trim().ToLower() == request.Name.Trim().ToLower() && !x.IsDeleted, cancellationToken);

                if (exists)
                    return ApiResponse<string>.Failure(new ErrorModel("يوجد بنك آخر بنفس الاسم", AppStatusCode.Conflict));

                if (!string.IsNullOrWhiteSpace(request.AccountNumber))
                {
                    var accountNumberExists = await _unitOfWork.Repository<Bank>()
                        .AnyAsync(x => x.AccountNumber == request.AccountNumber.Trim() && !x.IsDeleted, cancellationToken);

                    if (accountNumberExists)
                        return ApiResponse<string>.Failure(new ErrorModel("يوجد بنك آخر بنفس رقم الحساب", AppStatusCode.Conflict));
                }

                if (request.InitialBalance < 0)
                    return ApiResponse<string>.Failure(new ErrorModel("لا يمكن أن يكون الرصيد الابتدائي سالب", AppStatusCode.Failed));

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var bank = new Bank
                {
                    AccountId = request.AccountId,
                    Name = request.Name.Trim(),
                    Code = request.Code?.Trim(),
                    AccountNumber = request.AccountNumber?.Trim(),
                    Currency = request.Currency.Trim(),
                    InitialBalance = request.InitialBalance,
                    CurrentBalance = request.InitialBalance,
                };

                await _unitOfWork.Repository<Bank>().AddAsync(bank, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);


                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, bank.Id.ToString());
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
                if (id <= 0)
                    return ApiResponse<string>.Failure(new ErrorModel("رقم البنك غير صحيح", AppStatusCode.Failed));

                var bank = await _unitOfWork.Repository<Bank>()
                    .Query(x => x.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (bank == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                bool isDeleting = !bank.IsDeleted;

                if (isDeleting)
                {
                    bool hasAdditionNotices = await _unitOfWork.Repository<AdditionNotice>()
                        .AnyAsync(x => x.BankId == id && !x.IsDeleted, cancellationToken);

                    bool hasDebitNotices = await _unitOfWork.Repository<DebitNotice>()
                        .AnyAsync(x => x.BankId == id && !x.IsDeleted, cancellationToken);

                    if (hasAdditionNotices || hasDebitNotices)
                    {
                        string message = "لا يمكن حذف البنك لأنه مرتبط ب";
                        if (hasAdditionNotices && hasDebitNotices)
                            message += " إشعارات إضافة وخصم";
                        else if (hasAdditionNotices)
                            message += " إشعارات إضافة";
                        else
                            message += " إشعارات خصم";

                        return ApiResponse<string>.Failure(new ErrorModel(message, AppStatusCode.Conflict));
                    }
                }

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                bank.IsDeleted = isDeleting;

                _unitOfWork.Repository<Bank>().Update(bank);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var successMessage = isDeleting ? "تم حذف البنك بنجاح" : "تم استعادة البنك بنجاح";
                return ApiResponse<string>.Success(AppErrors.Success, successMessage);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<BankResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Use specification for filtering, searching, sorting, and pagination
                var spec = new BankSpecification(request);

                // Get paged data
                var banks = await _unitOfWork.Repository<Bank>().ListAsync(spec, cancellationToken);

                // Get total count (disable pagination in spec)
                var countSpec = new BankSpecification(request);
                countSpec.DisablePagination();
                var totalCount = await _unitOfWork.Repository<Bank>().CountBySpecAsync(countSpec, cancellationToken);

                // Map entities to response DTOs
                var data = banks.Select(bank => new BankResponse
                {
                    Id = bank.Id,
                    Name = bank.Name,
                    Code = bank.Code,
                    AccountId = bank.AccountId,
                    AccountNumber = bank.AccountNumber,
                    Currency = bank.Currency,
                    InitialBalance = bank.InitialBalance,
                    IsDeleted= bank.IsDeleted,                  
                    CreatedById = bank.CreatedById,
                    CreatedBy = bank.CreatedBy,
                    CreatedOn = bank.CreatedOn,
                    UpdatedById = bank.UpdatedById,
                    UpdatedBy = bank.UpdatedBy,
                    UpdatedOn = bank.UpdatedOn
                }).ToList();

                var pagedResponse = new PagedResponse<BankResponse>(data, totalCount, request.PageNumber, request.PageSize);

                return ApiResponse<PagedResponse<BankResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception)
            {
                return ApiResponse<PagedResponse<BankResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<BankResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ApiResponse<BankResponse>.Failure(new ErrorModel("Invalid bank id.", AppStatusCode.Failed));

            var spec = new BankSpecification(id);



            var bank = await _unitOfWork.Repository<Bank>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (bank == null)
                return ApiResponse<BankResponse>.Failure(AppErrors.NotFound);


            var response = new BankResponse
            {
                Id = bank.Id,
                Name = bank.Name,
                Code = bank.Code,
                AccountNumber = bank.AccountNumber,
                AccountId = bank.AccountId,
                Currency = bank.Currency,
                InitialBalance = bank.InitialBalance,
                CreatedById = bank.CreatedById,
                CreatedBy = bank.CreatedBy,
                CreatedOn = bank.CreatedOn,
                UpdatedById = bank.UpdatedById,
                UpdatedBy = bank.UpdatedBy,
                UpdatedOn = bank.UpdatedOn
            };

            return ApiResponse<BankResponse>.Success(AppErrors.Success, response);
        }


        public async Task<ApiResponse<string>> UpdateAsync(int id, BankRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    return ApiResponse<string>.Failure(new ErrorModel("Bank name is required", AppStatusCode.Failed));

                if (string.IsNullOrWhiteSpace(request.Currency))
                    return ApiResponse<string>.Failure(new ErrorModel("Currency is required", AppStatusCode.Failed));

                var bank = await _unitOfWork.Repository<Bank>().GetByIdAsync(id, cancellationToken);
                if (bank == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                // Check for duplicate name (excluding current bank)
                var exists = await _unitOfWork.Repository<Bank>()
                    .AnyAsync(x => x.Name == request.Name.Trim() && x.Id != id && !x.IsDeleted, cancellationToken);
                if (exists)
                    return ApiResponse<string>.Failure(new ErrorModel("Bank with this name already exists", AppStatusCode.Conflict));
                bank.AccountId = request.AccountId;
                bank.Name = request.Name.Trim();
                bank.Code = request.Code?.Trim();
                bank.AccountNumber = request.AccountNumber?.Trim();
                bank.Currency = request.Currency.Trim();
                bank.InitialBalance = request.InitialBalance;

                await _unitOfWork.BeginTransactionAsync(cancellationToken);
                _unitOfWork.Repository<Bank>().Update(bank);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
