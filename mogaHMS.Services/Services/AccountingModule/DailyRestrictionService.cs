using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class DailyRestrictionService(IUnitOfWork unitOfWork) : IDailyRestrictionService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ApiResponse<string>> CreateAsync(DailyRestrictionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request == null)
                    return ApiResponse<string>.Failure(new ErrorModel("بيانات القيد مطلوبة", AppStatusCode.Failed));

                if (request.Details == null || !request.Details.Any())
                    return ApiResponse<string>.Failure(new ErrorModel("تفاصيل القيد مطلوبة", AppStatusCode.Failed));

                if (request.RestrictionDate > DateTime.UtcNow)
                    return ApiResponse<string>.Failure(
                        new ErrorModel("تاريخ القيد لا يمكن أن يكون في المستقبل", AppStatusCode.Failed));


                if (!Enum.TryParse<RestrictionTypes>(request.RestrictionType, true, out var restrictionType))
                    return ApiResponse<string>.Failure(new ErrorModel("نوع القيد غير صحيح", AppStatusCode.Failed));

                if (!Enum.TryParse<AccountingGuidances>(request.AccountingGuidance, true, out var accountingGuidance))
                    return ApiResponse<string>.Failure(new ErrorModel("التوجيه المحاسبي غير صحيح", AppStatusCode.Failed));

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var restriction = new DailyRestriction
                {
                    RestrictionNumber = await GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = request.RestrictionDate,
                    RestrictionType = restrictionType,
                    AccountingGuidance = accountingGuidance,
                    Description = request.Description,
                    IsFromTransaction = false,
                    Details = request.Details.Select(d => new DailyRestrictionDetail
                    {
                        AccountId = d.AccountId,
                        CostCenterId = d.CostCenterId,
                        Debit = d.Debit,
                        Credit = d.Credit,
                        Note = d.Note,
                    }).ToList()
                };

                await _unitOfWork.Repository<DailyRestriction>().AddAsync(restriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, restriction.Id.ToString());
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
                var restriction = await _unitOfWork.Repository<DailyRestriction>().GetByIdAsync(id, cancellationToken);
                if (restriction == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                restriction.IsDeleted = !restriction.IsDeleted;

                _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<DailyRestrictionResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new DailyRestrictionSpecification(searchRequest);

                // Get paged data
                var restrictions = await _unitOfWork.Repository<DailyRestriction>().ListAsync(spec, cancellationToken);

                // Get total count (disable pagination in spec)
                var countSpec = new DailyRestrictionSpecification(searchRequest);
                countSpec.DisablePagination();
                var totalCount = await _unitOfWork.Repository<DailyRestriction>().CountBySpecAsync(countSpec, cancellationToken);

                var data = restrictions.Select(x => new DailyRestrictionResponse
                {
                    Id = x.Id,
                    RestrictionNumber = x.RestrictionNumber,
                    RestrictionDate = x.RestrictionDate,
                    RestrictionType = x.RestrictionType.ToString(),
                    AccountingGuidance = x.AccountingGuidance.ToString(),
                    Description = x.Description,
                    IsDeleted = x.IsDeleted,
                    IsPosted = x.IsPosted,
                    PostedDate = x.PostedDate,
                    IsFromTransaction = x.IsFromTransaction,
                    Details = x.Details.Select(d => new DailyRestrictionDetailResponse
                    {
                        Id = d.Id,
                        AccountId = d.AccountId,
                        AccountName = d.Account?.NameAR ?? d.Account?.NameEN ?? "",
                        Debit = d.Debit,
                        Credit = d.Credit,
                        CostCenterId = d.CostCenterId,
                        CostCenterName = d.CostCenter?.NameAR,
                        Note = d.Note
                    }).ToList(),
                }).ToList();

                var pagedResponse = new PagedResponse<DailyRestrictionResponse>(data, totalCount, searchRequest.PageNumber, searchRequest.PageSize);

                return ApiResponse<PagedResponse<DailyRestrictionResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception)
            {
                return ApiResponse<PagedResponse<DailyRestrictionResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<DailyRestrictionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ApiResponse<DailyRestrictionResponse>.Failure(new ErrorModel("Invalid restriction id.", AppStatusCode.Failed));

            var spec = new DailyRestrictionSpecification(id);
            var restriction = await _unitOfWork.Repository<DailyRestriction>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (restriction == null)
                return ApiResponse<DailyRestrictionResponse>.Failure(AppErrors.NotFound);

            var response = new DailyRestrictionResponse
            {
                Id = restriction.Id,
                RestrictionNumber = restriction.RestrictionNumber,
                RestrictionDate = restriction.RestrictionDate,
                RestrictionType = restriction.RestrictionType.ToString(),
                AccountingGuidance = restriction.AccountingGuidance.ToString(),
                IsPosted = restriction.IsPosted,
                PostedDate = restriction.PostedDate,
                IsFromTransaction = restriction.IsFromTransaction,
                Description = restriction.Description,
                Details = restriction.Details?.Select(d => new DailyRestrictionDetailResponse
                {
                    Id = d.Id,
                    AccountId = d.AccountId,
                    AccountName = d.Account?.NameAR ?? d.Account?.NameEN,
                    CostCenterId = d.CostCenterId,
                    Debit = d.Debit,
                    Credit = d.Credit,
                    Note = d.Note,
                }).ToList() ?? [],
                CreatedById = restriction.CreatedById,
                CreatedBy = restriction.CreatedBy,
                CreatedOn = restriction.CreatedOn,
                UpdatedById = restriction.UpdatedById,
                UpdatedBy = restriction.UpdatedBy,
                UpdatedOn = restriction.UpdatedOn
            };

            return ApiResponse<DailyRestrictionResponse>.Success(AppErrors.Success, response);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, DailyRestrictionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var restriction = await _unitOfWork.Repository<DailyRestriction>().GetByIdAsync(id, cancellationToken);
                if (restriction == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (!Enum.TryParse<RestrictionTypes>(request.RestrictionType, true, out var restrictionType))
                    return ApiResponse<string>.Failure(new ErrorModel("نوع القيد غير صحيح", AppStatusCode.Failed));

                if (!Enum.TryParse<AccountingGuidances>(request.AccountingGuidance, true, out var accountingGuidance))
                    return ApiResponse<string>.Failure(new ErrorModel("التوجيه المحاسبي غير صحيح", AppStatusCode.Failed));

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                restriction.RestrictionDate = request.RestrictionDate;
                restriction.RestrictionType = restrictionType;
                restriction.AccountingGuidance = accountingGuidance;
                restriction.Description = request.Description;
                restriction.IsFromTransaction = false;

                if (restriction.Details != null && restriction.Details.Any())
                {
                    _unitOfWork.Repository<DailyRestrictionDetail>().RemoveRange(restriction.Details);
                    restriction.Details.Clear();
                }

                restriction.Details = request.Details.Select(d => new DailyRestrictionDetail
                {
                    AccountId = d.AccountId,
                    CostCenterId = d.CostCenterId,
                    Debit = d.Debit,
                    Credit = d.Credit,
                    Note = d.Note,
                }).ToList();

                _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, restriction.Id.ToString());
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<string> GenerateRestrictionNumberAsync(CancellationToken cancellationToken = default)
        {
            var year = DateTime.Now.Year;

            var count = await _unitOfWork.Repository<DailyRestriction>()
                .CountAsync(
        x => x.RestrictionDate.HasValue && x.RestrictionDate.Value.Year == year, cancellationToken);
            return $"DR-{year}-{(count + 1):D5}";
        }

        public async Task<ApiResponse<string>> PostRestrictionAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var restriction = await _unitOfWork.Repository<DailyRestriction>().GetByIdAsync(id, cancellationToken);
                if (restriction == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (restriction.IsPosted)
                    return ApiResponse<string>.Failure(new ErrorModel("القيد تم ترحيله مسبقًا", AppStatusCode.Failed));

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                restriction.IsPosted = !restriction.IsPosted;
                restriction.PostedDate = DateTime.UtcNow;

                _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, restriction.Id.ToString());
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

    }

}
