using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.CostCenterTree;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class CostCenterTreeService : ICostCenterTreeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CostCenterTreeService> _logger;

        public CostCenterTreeService(IUnitOfWork unitOfWork, ILogger<CostCenterTreeService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<CostCenterTreeResponse>> CreateAsync(CostCenterTreeRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var parent = request.ParentCostCenterId.HasValue
                    ? await _unitOfWork.Repository<CostCenterTree>().GetByIdAsync(request.ParentCostCenterId.Value, cancellationToken)
                    : null;

                if (parent != null && !parent.IsParent)
                {
                    parent.IsParent = true;
                    _unitOfWork.Repository<CostCenterTree>().Update(parent);
                }

                var numberResult = await GenerateCostCenterNumberAsync(request.ParentCostCenterId, cancellationToken);

                var newCenter = new CostCenterTree
                {
                    CostCenterNumber = numberResult.Result,
                    ParentCostCenterId = request.ParentCostCenterId,
                    CostLevel = parent != null ? parent.CostLevel + 1 : 1,
                    NameAR = request.NameAR,
                    NameEN = request.NameEN ?? request.NameAR,
                    IsActive = request.IsActive,
                    IsParent = request.IsParent,
                    AllowPosting = request.AllowPosting,
                    IsExpenses = request.IsExpenses,
                    DisplayOrder = request.DisplayOrder
                };

                await _unitOfWork.Repository<CostCenterTree>().AddAsync(newCenter, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var response = await MapToResponseAsync(newCenter, cancellationToken);
                return ApiResponse<CostCenterTreeResponse>.Success(AppErrors.AddSuccess, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating cost center");
                return ApiResponse<CostCenterTreeResponse>.Failure(AppErrors.TransactionFailed);
            }
        }
        public async Task<ApiResponse<CostCenterTreeResponse>> UpdateAsync(int id, CostCenterTreeRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var center = await _unitOfWork.Repository<CostCenterTree>().GetByIdAsync(id, cancellationToken);
                if (center == null)
                    return ApiResponse<CostCenterTreeResponse>.Failure(AppErrors.NotFound);

                CostCenterTree? parentCenter = null;
                if (request.ParentCostCenterId.HasValue)
                {
                    parentCenter = await _unitOfWork.Repository<CostCenterTree>()
                        .GetByIdAsync(request.ParentCostCenterId.Value, cancellationToken);

                    if (parentCenter == null)
                        return ApiResponse<CostCenterTreeResponse>.Failure(new ErrorModel("مركز التكلفة الأب غير موجود.", AppStatusCode.NotFound));

                    if (parentCenter.Id == id)
                        return ApiResponse<CostCenterTreeResponse>.Failure(new ErrorModel("لا يمكن أن يكون مركز التكلفة أبًا لنفسه.", AppStatusCode.Failed));

                    if (!parentCenter.IsParent)
                    {
                        parentCenter.IsParent = true;
                        _unitOfWork.Repository<CostCenterTree>().Update(parentCenter);
                    }
                }

                center.ParentCostCenterId = request.ParentCostCenterId;
                center.CostLevel = parentCenter != null ? parentCenter.CostLevel + 1 : 1;
                center.NameAR = request.NameAR;
                center.NameEN = request.NameEN ?? request.NameAR;
                center.IsActive = request.IsActive;
                center.IsParent = request.IsParent;
                center.AllowPosting = request.AllowPosting;
                center.IsExpenses = request.IsExpenses;
                center.DisplayOrder = request.DisplayOrder;

                // لو عايز تولد رقم مركز تكلفة جديد عند تغيير الأب
                if (center.ParentCostCenterId != request.ParentCostCenterId)
                {
                    var numberResult = await GenerateCostCenterNumberAsync(request.ParentCostCenterId, cancellationToken);
                    if (numberResult.IsSuccess)
                        center.CostCenterNumber = numberResult.Result;
                }

                _unitOfWork.Repository<CostCenterTree>().Update(center);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var response = await MapToResponseAsync(center, cancellationToken);
                return ApiResponse<CostCenterTreeResponse>.Success(AppErrors.UpdateSuccess, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cost center {Id}", id);
                return ApiResponse<CostCenterTreeResponse>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var center = await _unitOfWork.Repository<CostCenterTree>().GetByIdAsync(id, cancellationToken);
                if (center == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                _unitOfWork.Repository<CostCenterTree>().Remove(center);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting cost center {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
        public async Task<ApiResponse<CostCenterTreeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var center = await _unitOfWork.Repository<CostCenterTree>()
                    .Query(x => x.Id == id)
                    .Include(x => x.ParentCostCenter)
                    .FirstOrDefaultAsync(cancellationToken);

                if (center == null)
                    return ApiResponse<CostCenterTreeResponse>.Failure(AppErrors.NotFound);

                var response = await MapToResponseAsync(center, cancellationToken);
                return ApiResponse<CostCenterTreeResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cost center {Id}", id);
                return ApiResponse<CostCenterTreeResponse>.Failure(AppErrors.TransactionFailed);
            }
        }
        public async Task<ApiResponse<List<CostCenterTreeResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new CostCenterTreeSpecification(request, asNoTracking: true);
                var centers = await _unitOfWork.Repository<CostCenterTree>().ListAsync(spec, cancellationToken);

                var results = new List<CostCenterTreeResponse>();
                foreach (var c in centers)
                    results.Add(await MapToResponseAsync(c, cancellationToken));

                return ApiResponse<List<CostCenterTreeResponse>>.Success(AppErrors.Success, results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cost center tree list");
                return ApiResponse<List<CostCenterTreeResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }
        public async Task<ApiResponse<List<CostCenterTreeResponse>>> GetHierarchicalAsync(string? searchText = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var centers = await _unitOfWork.Repository<CostCenterTree>().GetAllAsync(cancellationToken);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    searchText = searchText.Trim();
                    centers = centers.Where(c =>
                        c.NameAR.Contains(searchText) ||
                        (c.NameEN != null && c.NameEN.Contains(searchText)) ||
                        c.CostCenterNumber.Contains(searchText)).ToList();
                }

                var responses = centers.Select(c => new CostCenterTreeResponse
                {
                    Id = c.Id,
                    ParentCostCenterId = c.ParentCostCenterId,
                    CostCenterNumber = c.CostCenterNumber,
                    CostLevel = c.CostLevel,
                    NameAR = c.NameAR,
                    NameEN = c.NameEN,
                    IsActive = c.IsActive,
                    IsParent = c.IsParent,
                    AllowPosting = c.AllowPosting,
                    IsExpenses = c.IsExpenses,
                    DisplayOrder = c.DisplayOrder,
                    Children = new List<CostCenterTreeResponse>()
                }).ToList();

                var lookup = responses.ToDictionary(x => x.Id, x => x);
                var roots = new List<CostCenterTreeResponse>();

                foreach (var c in responses)
                {
                    if (c.ParentCostCenterId.HasValue && lookup.ContainsKey(c.ParentCostCenterId.Value))
                        lookup[c.ParentCostCenterId.Value].Children.Add(c);
                    else
                        roots.Add(c);
                }

                return ApiResponse<List<CostCenterTreeResponse>>.Success(AppErrors.Success, roots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching hierarchical cost center tree");
                return ApiResponse<List<CostCenterTreeResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> GenerateCostCenterNumberAsync(int? parentCostCenterId, CancellationToken cancellationToken = default)
        {
            try
            {
                string costCenterNumber;

                if (!parentCostCenterId.HasValue)
                {
                    var maxParent = await _unitOfWork.Repository<CostCenterTree>()
                        .Query(a => a.ParentCostCenterId == null)
                        .MaxAsync(a => (int?)Convert.ToInt32(a.CostCenterNumber), cancellationToken) ?? 0;

                    costCenterNumber = (maxParent + 1).ToString();
                }
                else
                {
                    var parent = await _unitOfWork.Repository<CostCenterTree>()
                        .GetByIdAsync(parentCostCenterId.Value, cancellationToken);

                    if (parent == null)
                        return ApiResponse<string>.Failure(new ErrorModel("Parent cost center not found", AppStatusCode.NotFound));

                    var maxChild = await _unitOfWork.Repository<CostCenterTree>()
                        .Query(a => a.ParentCostCenterId == parentCostCenterId)
                        .MaxAsync(a => (int?)Convert.ToInt32(a.CostCenterNumber.Substring(parent.CostCenterNumber.Length)), cancellationToken) ?? 0;

                    costCenterNumber = $"{parent.CostCenterNumber}{(maxChild + 1):D2}";
                }

                return ApiResponse<string>.Success(AppErrors.Success, costCenterNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating cost center number");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task<CostCenterTreeResponse> MapToResponseAsync(CostCenterTree entity, CancellationToken cancellationToken)
        {
            var parent = entity.ParentCostCenterId.HasValue
                ? await _unitOfWork.Repository<CostCenterTree>().GetByIdAsync(entity.ParentCostCenterId.Value, cancellationToken)
                : null;

            return new CostCenterTreeResponse
            {
                Id = entity.Id,
                ParentCostCenterId = entity.ParentCostCenterId,
                ParentName = parent?.NameAR,
                CostCenterNumber = entity.CostCenterNumber,
                CostLevel = entity.CostLevel,
                NameAR = entity.NameAR,
                NameEN = entity.NameEN,
                IsActive = entity.IsActive,
                IsParent = entity.IsParent,
                AllowPosting = entity.AllowPosting,
                IsExpenses = entity.IsExpenses,
                DisplayOrder = entity.DisplayOrder
            };
        }
    }
}
