using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.Settings;

public class DepartmentService : IDepartmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encService;
    private readonly IFileService _fileService;
    public DepartmentService(IUnitOfWork unitOfWork, IEncounterCodeGenerator encounterCodeGenerator, IFileService fileService)
    {
        _unitOfWork = unitOfWork;
        _encService = encounterCodeGenerator;
        _fileService = fileService;
    }

    public async Task<ApiResponse<PagedResponse<DepartmentResponse>>> GetAllAsync(
    SearchRequest request,
    CancellationToken cancellationToken = default)
    {
        var spec = new DepartmentSpecification(request);
        var countSpec = new DepartmentSpecification(request);
        countSpec.DisablePagination();

        var departments = await _unitOfWork.Repository<Department>()
            .ListAsync(spec, cancellationToken);

        var totalCount = await _unitOfWork.Repository<Department>()
            .CountBySpecAsync(countSpec, cancellationToken);

        var response = departments.Select(MapToResponse).ToList();

        return ApiResponse<PagedResponse<DepartmentResponse>>
            .Success(AppErrors.Success,
                new PagedResponse<DepartmentResponse>(
                    response,
                    totalCount,
                    request.PageNumber,
                    request.PageSize));
    }


    public async Task<ApiResponse<DepartmentResponse>> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        var spec = new DepartmentSpecification(id);

        var department = await _unitOfWork.Repository<Department>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (department == null)
            return ApiResponse<DepartmentResponse>
                .Failure(AppErrors.NotFound);

        return ApiResponse<DepartmentResponse>
            .Success(AppErrors.Success, MapToResponse(department));
    }

    public async Task<ApiResponse<string>> CreateAsync(
    CreateDepartmentRequest request,
    CancellationToken cancellationToken = default)
    {
        var exists = await _unitOfWork.Repository<Department>()
            .AnyAsync(x => x.Name == request.Name && !x.IsDeleted, cancellationToken);

        if (exists)
            return ApiResponse<string>.Failure(AppErrors.AlreadyExists);

        var department = new Department
        {
            Name = request.Name,
            Description = request.Description
        };

        await _unitOfWork.Repository<Department>()
            .AddAsync(department, cancellationToken);

        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success);
    }


    public async Task<ApiResponse<string>> UpdateAsync(
    int id,
    CreateDepartmentRequest request,
    CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Repository<Department>()
            .GetByIdAsync(id, cancellationToken);

        if (department == null || department.IsDeleted)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        var exists = await _unitOfWork.Repository<Department>()
            .AnyAsync(x =>
                x.Id != id &&
                x.Name == request.Name &&
                !x.IsDeleted,
                cancellationToken);

        if (exists)
            return ApiResponse<string>.Failure(AppErrors.AlreadyExists);

        department.Name = request.Name;
        department.Description = request.Description;

        _unitOfWork.Repository<Department>().Update(department);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success);
    }

    public async Task<ApiResponse<string>> DeleteAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Repository<Department>()
            .GetByIdAsync(id, cancellationToken);

        if (department == null || department.IsDeleted)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        department.IsDeleted = true;

        _unitOfWork.Repository<Department>().Update(department);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success);
    }


    private static DepartmentResponse MapToResponse(Department department)
    {
        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            IsDeleted = department.IsDeleted
        };
    }

}
