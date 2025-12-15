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

public class MedicalServiceService : IMedicalService
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encService;
    private readonly IFileService _fileService;
    public MedicalServiceService(IUnitOfWork unitOfWork, IEncounterCodeGenerator encounterCodeGenerator, IFileService fileService)
    {
        _unitOfWork = unitOfWork;
        _encService = encounterCodeGenerator;
        _fileService = fileService;
    }
    public async Task<ApiResponse<PagedResponse<MedicalServiceResponse>>> GetAllAsync(
    SearchRequest request,
    CancellationToken cancellationToken = default)
    {
        var spec = new MedicalServiceSpecification(request);
        var countSpec = new MedicalServiceSpecification(request);
        countSpec.DisablePagination();

        var services = await _unitOfWork.Repository<MedicalService>()
            .ListAsync(spec, cancellationToken);

        var totalCount = await _unitOfWork.Repository<MedicalService>()
            .CountBySpecAsync(countSpec, cancellationToken);

        var response = services.Select(MapToResponse).ToList();

        return ApiResponse<PagedResponse<MedicalServiceResponse>>
            .Success(AppErrors.Success,
                new PagedResponse<MedicalServiceResponse>(
                    response,
                    totalCount,
                    request.PageNumber,
                    request.PageSize));
    }

    public async Task<ApiResponse<MedicalServiceResponse>> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        var spec = new MedicalServiceSpecification(id);

        var service = await _unitOfWork.Repository<MedicalService>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (service == null)
            return ApiResponse<MedicalServiceResponse>
                .Failure(AppErrors.NotFound);

        return ApiResponse<MedicalServiceResponse>
            .Success(AppErrors.Success, MapToResponse(service));
    }


    public async Task<ApiResponse<string>> CreateAsync(
    MedicalServiceRequest request,
    CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var exists = await _unitOfWork.Repository<MedicalService>()
                .AnyAsync(x =>
                    x.Name == request.Name &&
                    x.Type == request.Type &&
                    !x.IsDeleted,
                    cancellationToken);

            if (exists)
                return ApiResponse<string>.Failure(AppErrors.AlreadyExists);

            var service = new MedicalService
            {
                Name = request.Name,
                Price = request.Price,
                Type = request.Type,
                DepartmentId = request.DepartmentId
            };

            await _unitOfWork.Repository<MedicalService>()
                .AddAsync(service, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            if (request.WeekDays?.Any() == true)
            {
                var schedules = request.WeekDays.Select(day =>
                    new MedicalServiceSchedule
                    {
                        MedicalServiceId = service.Id,
                        WeekDay = day
                    }).ToList();

                await _unitOfWork.Repository<MedicalServiceSchedule>()
                    .AddRangeAsync(schedules, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }



    public async Task<ApiResponse<string>> UpdateAsync(
    int id,
    MedicalServiceRequest request,
    CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var service = await _unitOfWork.Repository<MedicalService>()
                .GetByIdAsync(id, cancellationToken);

            if (service == null || service.IsDeleted)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            var exists = await _unitOfWork.Repository<MedicalService>()
                .AnyAsync(x =>
                    x.Id != id &&
                    x.Name == request.Name &&
                    x.Type == request.Type &&
                    !x.IsDeleted,
                    cancellationToken);

            if (exists)
                return ApiResponse<string>.Failure(AppErrors.AlreadyExists);

            service.Name = request.Name;
            service.Price = request.Price;
            service.Type = request.Type;
            service.DepartmentId = request.DepartmentId;

            _unitOfWork.Repository<MedicalService>().Update(service);

            var oldSchedules = await _unitOfWork.Repository<MedicalServiceSchedule>()
                .Query(x => x.MedicalServiceId == id && !x.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var s in oldSchedules)
                s.IsDeleted = true;

            if (request.WeekDays?.Any() == true)
            {
                var newSchedules = request.WeekDays.Select(day =>
                    new MedicalServiceSchedule
                    {
                        MedicalServiceId = id,
                        WeekDay = day
                    }).ToList();

                await _unitOfWork.Repository<MedicalServiceSchedule>()
                    .AddRangeAsync(newSchedules, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }


    public async Task<ApiResponse<string>> DeleteAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        var service = await _unitOfWork.Repository<MedicalService>()
            .GetByIdAsync(id, cancellationToken);

        if (service == null || service.IsDeleted)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        service.IsDeleted = true;
        _unitOfWork.Repository<MedicalService>().Update(service);

        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success);
    }



    private static MedicalServiceResponse MapToResponse(MedicalService service)
    {
        return new MedicalServiceResponse
        {
            Id = service.Id,
            Name = service.Name,
            Price = service.Price ?? 0,
            Type = service.Type,

            DepartmentId = service.DepartmentId,
            DepartmentName = service.Department?.Name,

            MedicalServiceSchedules = service.Schedules
                .Where(x => !x.IsDeleted)
                .Select(s => new MedicalServiceScheduleResponse
                {
                    Id = s.Id,
                    WeekDay = s.WeekDay
                })
                .ToList()
        };
    }

}
