using mogaHMS.Domain.Contracts.Inventory.Stores;
using mogaHMS.Domain.Interfaces.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.InventoryModule
{
    public class StoreTypeService(IUnitOfWork unitOfWork) : IStoreTypeService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ApiResponse<string>> CreateAsync(StoreTypeRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var storeType = new StoreType
                {
                    Name = request.Name,
                };

                await _unitOfWork.Repository<StoreType>().AddAsync(storeType, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, storeType.Id.ToString());

            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }

        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var storeType = await _unitOfWork.Repository<StoreType>().GetByIdAsync(id, cancellationToken);

                if (storeType == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);


                var hasStores = await _unitOfWork.Repository<Store>()
                    .AnyAsync(s => s.StoreTypeId == id, cancellationToken);

                if (hasStores)
                    return ApiResponse<string>.Failure(
                        new ErrorModel("لا يمكن حذف نوع مخزن مرتبط بمخازن", AppErrors.TransactionFailed.Status)
                    );


                storeType.IsDeleted = !storeType.IsDeleted;

                _unitOfWork.Repository<StoreType>().Update(storeType);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(
                    new ErrorModel(AppErrors.DeleteSuccess.Message, AppErrors.DeleteSuccess.Status)
                );
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<IReadOnlyList<StoreTypeResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            var query = _unitOfWork.Repository<StoreType>().Query();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(st => st.Name.ToLower().Contains(request.SearchTerm.ToLower()));
            }

            var storeTypes = await query
                .Select(st => new StoreTypeResponse
                {
                    Id = st.Id,
                    Name = st.Name,
                    IsDeleted = st.IsDeleted,
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<IReadOnlyList<StoreTypeResponse>>.Success(AppErrors.Success, storeTypes);

        }

        public async Task<ApiResponse<StoreTypeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var storeType = await _unitOfWork.Repository<StoreType>()
                .Query(x => x.Id == id && !x.IsDeleted)
                .Include(x => x.CreatedBy)
                .Include(x => x.UpdatedBy)
                .FirstOrDefaultAsync(cancellationToken);

            if (storeType == null || storeType.IsDeleted)
                return ApiResponse<StoreTypeResponse>.Failure(AppErrors.NotFound);


            var storeTypeResponse = new StoreTypeResponse
            {
                Id = storeType.Id,
                Name = storeType.Name,
                CreatedBy = storeType.CreatedBy,
                CreatedById = storeType.CreatedById,
                CreatedOn = storeType.CreatedOn,
                UpdatedBy = storeType.UpdatedBy,
                UpdatedById = storeType.UpdatedById,
                UpdatedOn = storeType.UpdatedOn
            };

            return ApiResponse<StoreTypeResponse>.Success(AppErrors.Success, storeTypeResponse);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, StoreTypeRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var storeType = await _unitOfWork.Repository<StoreType>().GetByIdAsync(id, cancellationToken);
                if (storeType == null || storeType.IsDeleted)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                storeType.Name = request.Name;

                _unitOfWork.Repository<StoreType>().Update(storeType);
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
