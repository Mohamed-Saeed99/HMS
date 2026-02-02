using mogaHMS.Domain.Contracts.Inventory.Items;
using mogaHMS.Domain.Interfaces.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.InventoryModule
{
    public class MainGroupService(IUnitOfWork unitOfWork) : IMainGroupService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ApiResponse<string>> CreateMainGroupAsync(MainGroupRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var mainGroup = new MainGroup
                {
                    Name = request.Name,
                };

                await _unitOfWork.Repository<MainGroup>().AddAsync(mainGroup, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }

        }

        public async Task<ApiResponse<string>> DeleteMainGroupAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var mainGroup = await _unitOfWork.Repository<MainGroup>().GetByIdAsync(id, cancellationToken);

                if (mainGroup == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var hasGroup = await _unitOfWork.Repository<ItemGroup>()
                    .AnyAsync(i => i.MainGroupId == id, cancellationToken);

                if (hasGroup)
                {
                    return ApiResponse<string>.Failure(
                        new ErrorModel("لا يمكن حذف مجموعة رآيسية تحتوي على مجموعة أصناف مرتبطة بها", AppErrors.TransactionFailed.Status)
                    );
                }

                mainGroup.IsDeleted = !mainGroup.IsDeleted;
                _unitOfWork.Repository<MainGroup>().Update(mainGroup);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var message = mainGroup.IsDeleted ? AppErrors.DeleteSuccess.Message : "تمت استعادة المجموعة  بنجاح";
                return ApiResponse<string>.Success(new ErrorModel(message, AppErrors.DeleteSuccess.Status));
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<IReadOnlyList<MainGroupResponse>>> GetAllMainGroupsAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            var query = _unitOfWork.Repository<MainGroup>()
             .Query();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(mg => mg.Name.ToLower().Contains(search));
            }

            var mainGroups = await query
                .Select(mg => new MainGroupResponse
                {
                    Id = mg.Id,
                    Name = mg.Name,
                    IsDeleted = mg.IsDeleted,
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<IReadOnlyList<MainGroupResponse>>.Success(AppErrors.Success, mainGroups);

        }

        public async Task<ApiResponse<MainGroupResponse>> GetMainGroupByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var mainGroup = await _unitOfWork.Repository<MainGroup>()
                .Query(mg => mg.Id == id && !mg.IsDeleted)
                .Include(x => x.CreatedBy)
                .Include(x => x.UpdatedBy)
                .Select(mg => new MainGroupResponse
                {
                    Id = mg.Id,
                    Name = mg.Name,

                    CreatedBy = mg.CreatedBy,
                    UpdatedBy = mg.UpdatedBy,
                    CreatedById = mg.CreatedById,

                    CreatedOn = mg.CreatedOn,
                    UpdatedOn = mg.UpdatedOn,
                    UpdatedById = mg.UpdatedById,
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (mainGroup == null)
                return ApiResponse<MainGroupResponse>.Failure(AppErrors.NotFound);

            return ApiResponse<MainGroupResponse>.Success(AppErrors.Success, mainGroup);

        }

        public async Task<ApiResponse<string>> UpdateMainGroupAsync(int id, MainGroupRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var mainGroup = await _unitOfWork.Repository<Domain.Entities.MainGroup>().GetByIdAsync(id, cancellationToken);
                if (mainGroup == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                mainGroup.Name = request.Name;

                _unitOfWork.Repository<MainGroup>().Update(mainGroup);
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
