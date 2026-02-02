using mogaHMS.Domain.Contracts.AccountingModule.AccountingGuidance;
using mogaHMS.Domain.Contracts.AccountingModule;

using mogaHMS.Domain.Interfaces.AccountingModule;
using mogaHMS.Domain.Interfaces.AccountingModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using mogaHMS.Domain.Interfaces.AccountingGuidance;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class AccountingGuidanceService : IAccountingGuidanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AccountingGuidanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> CreateAsync(
            AccountingGuidanceRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var existingGuidance = await _unitOfWork.Repository<AccountingGuidance>()
                    .AnyAsync(x => x.Name == request.Name && !x.IsDeleted, cancellationToken);

                if (existingGuidance)
                    return ApiResponse<string>.Failure(
                        new ErrorModel("التوجيه المحاسبي موجود مسبقاً", AppStatusCode.Conflict));

                var guidance = new AccountingGuidance
                {
                    Name = request.Name,
                };

                await _unitOfWork.Repository<AccountingGuidance>().AddAsync(guidance, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, guidance.Id.ToString());
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var guidance = await _unitOfWork.Repository<AccountingGuidance>()
                    .GetByIdAsync(id, cancellationToken);
                if (guidance == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                guidance.IsDeleted = true;
                _unitOfWork.Repository<AccountingGuidance>().Update(guidance);
                await _unitOfWork.CompleteAsync(cancellationToken);
                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
            //try
            //{
            //    var guidance = await _unitOfWork.Repository<AccountingGuidance>()
            //        .GetByIdAsync(id, cancellationToken);

            //    if (guidance == null)
            //        return ApiResponse<string>.Failure(AppErrors.NotFound);

            //    // Check if guidance is used in any daily restrictions
            //    var isUsed = await _unitOfWork.Repository<DailyRestriction>()
            //        .AnyAsync(x => x.AccountingGuidance == id && !x.IsDeleted, cancellationToken);

            //    if (isUsed)
            //        return ApiResponse<string>.Failure(
            //            new ErrorModel("لا يمكن حذف التوجيه المحاسبي لارتباطه بقيود يومية", AppStatusCode.Conflict));

            //    guidance.IsDeleted = true;
            //    _unitOfWork.Repository<AccountingGuidance>().Update(guidance);
            //    await _unitOfWork.CompleteAsync(cancellationToken);

            //    return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            //}
            //catch (Exception)
            //{
            //    return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            //}
        }

        public async Task<ApiResponse<IReadOnlyList<AccountingGuidanceResponse>>> GetAllAsync(
            SearchRequest searchRequest,
            CancellationToken cancellationToken)
        {
            try
            {
                var query = _unitOfWork.Repository<AccountingGuidance>()
                    .Query(x => !x.IsDeleted);

                // Apply search
                if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm))
                {
                    query = query.Where(x => x.Name.Contains(searchRequest.SearchTerm));
                }

                query = query
                    .Include(x => x.CreatedBy)
                    .Include(x => x.UpdatedBy);

                var guidances = await query.ToListAsync(cancellationToken);

                var responses = guidances.Select(g => new AccountingGuidanceResponse
                {
                    Id = g.Id,
                    Name = g.Name,
                    CreatedById = g.CreatedById,
                    CreatedBy = g.CreatedBy,
                    CreatedOn = g.CreatedOn,
                    UpdatedById = g.UpdatedById,
                    UpdatedBy = g.UpdatedBy,
                    UpdatedOn = g.UpdatedOn
                }).ToList();

                return ApiResponse<IReadOnlyList<AccountingGuidanceResponse>>.Success(
                    AppErrors.Success,
                    responses);
            }
            catch (Exception)
            {
                return ApiResponse<IReadOnlyList<AccountingGuidanceResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<AccountingGuidanceResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                var guidance = await _unitOfWork.Repository<AccountingGuidance>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.CreatedBy)
                    .Include(x => x.UpdatedBy)
                    .FirstOrDefaultAsync(cancellationToken);

                if (guidance == null)
                    return ApiResponse<AccountingGuidanceResponse>.Failure(AppErrors.NotFound);

                var response = new AccountingGuidanceResponse
                {
                    Id = guidance.Id,
                    Name = guidance.Name,
                    CreatedById = guidance.CreatedById,
                    CreatedBy = guidance.CreatedBy,
                    CreatedOn = guidance.CreatedOn,
                    UpdatedById = guidance.UpdatedById,
                    UpdatedBy = guidance.UpdatedBy,
                    UpdatedOn = guidance.UpdatedOn
                };

                return ApiResponse<AccountingGuidanceResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                return ApiResponse<AccountingGuidanceResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(
            int id,
            AccountingGuidanceRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var guidance = await _unitOfWork.Repository<AccountingGuidance>()
                    .GetByIdAsync(id, cancellationToken);

                if (guidance == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var existingGuidance = await _unitOfWork.Repository<AccountingGuidance>()
                    .AnyAsync(x => x.Id != id && x.Name == request.Name && !x.IsDeleted, cancellationToken);

                if (existingGuidance)
                    return ApiResponse<string>.Failure(
                        new ErrorModel("التوجيه المحاسبي موجود مسبقاً", AppStatusCode.Conflict));

                guidance.Name = request.Name;

                _unitOfWork.Repository<AccountingGuidance>().Update(guidance);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
