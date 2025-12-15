using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.HMS;
using mogaHMS.Services.Specifications;

namespace mogaHMS.Services.Services.HMS;

public class WardService : IWardService
{
    private readonly IUnitOfWork _unitOfWork;

    public WardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<string>> CreateAsync(
        WardRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed ,"Name is required");

            var exists = await _unitOfWork.Repository<Ward>()
                .AnyAsync(w => !w.IsDeleted && w.Name == request.Name, cancellationToken);

            if (exists)
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "Ward already exists");

            var ward = new Ward
            {
                Name = request.Name
            };

            await _unitOfWork.Repository<Ward>().AddAsync(ward, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success, "Ward created successfully");
        }
        catch
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> UpdateAsync(
        int id,
        WardRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var ward = await _unitOfWork.Repository<Ward>()
                .GetByIdAsync(id, cancellationToken);

            if (ward == null || ward.IsDeleted)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            ward.Name = request.Name;

            _unitOfWork.Repository<Ward>().Update(ward);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success, "Ward updated successfully");
        }
        catch
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var ward = await _unitOfWork.Repository<Ward>()
                .GetByIdAsync(id, cancellationToken);

            if (ward == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            ward.IsDeleted = !ward.IsDeleted;

            _unitOfWork.Repository<Ward>().Update(ward);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success, "Ward deleted successfully");
        }
        catch
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<WardResponse>> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new WardSpecification(id);

            var ward = await _unitOfWork.Repository<Ward>()
                .GetEntityWithSpecAsync(spec, cancellationToken);

            if (ward == null)
                return ApiResponse<WardResponse>.Failure(AppErrors.NotFound);

            var response = new WardResponse
            {
                Id = ward.Id,
                Name = ward.Name,
                Rooms = ward.Rooms
            };

            return ApiResponse<WardResponse>
                .Success(AppErrors.Success, response);
        }
        catch
        {
            return ApiResponse<WardResponse>
                .Failure(AppErrors.TransactionFailed);
        }
    }


    public async Task<ApiResponse<PagedResponse<WardResponse>>> GetAllAsync(
    SearchRequest request,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new WardSpecification(request);
            var wards = await _unitOfWork.Repository<Ward>()
                .ListAsync(spec, cancellationToken);

            var countSpec = new WardSpecification(request);
            countSpec.DisablePagination();

            var totalCount = await _unitOfWork.Repository<Ward>()
                .CountBySpecAsync(countSpec, cancellationToken);

            var response = wards.Select(w => new WardResponse
            {
                Id = w.Id,
                Name = w.Name
            }).ToList();

            var pagedResult = new PagedResponse<WardResponse>(
                response,
                totalCount,
                request.PageNumber,
                request.PageSize);

            return ApiResponse<PagedResponse<WardResponse>>.Success(AppErrors.Success, pagedResult);
        }
        catch
        {
            return ApiResponse<PagedResponse<WardResponse>>
                .Failure(AppErrors.TransactionFailed);
        }
    }
}
