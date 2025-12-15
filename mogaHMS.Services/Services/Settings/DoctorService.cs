using Azure;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Common;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.Settings;

public class DoctorService : IDoctorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encService;
    private readonly IFileService _fileService;
    public DoctorService(IUnitOfWork unitOfWork, IEncounterCodeGenerator encounterCodeGenerator, IFileService fileService)
    {
        _unitOfWork = unitOfWork;
        _encService = encounterCodeGenerator;
        _fileService = fileService;
    }

    public async Task<ApiResponse<PagedResponse<DoctorsResponse>>> GetAllAsync( SearchRequest request, CancellationToken cancellationToken = default)
    {
        var spec = new DoctorSpecification(request);

        var countSpec = new DoctorSpecification(request);
        countSpec.DisablePagination();

        var entities = await _unitOfWork.Repository<Doctor>()
            .ListAsync(spec, cancellationToken);

        var totalCount = await _unitOfWork.Repository<Doctor>()
            .CountBySpecAsync(countSpec, cancellationToken);

        var response = entities.Select(MapToResponse).ToList();

        return ApiResponse<PagedResponse<DoctorsResponse>>
            .Success(AppErrors.Success,
                new PagedResponse<DoctorsResponse>(
                    response,
                    totalCount,
                    request.PageNumber,
                    request.PageSize));
    }

    public async Task<ApiResponse<DoctorsResponse>> GetByIdAsync( int id, CancellationToken cancellationToken = default)
    {
        var spec = new DoctorSpecification(id);

        var entity = await _unitOfWork.Repository<Doctor>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (entity == null)
            return ApiResponse<DoctorsResponse>.Failure(AppErrors.NotFound);

        return ApiResponse<DoctorsResponse>
            .Success(AppErrors.Success, MapToResponse(entity));
    }

    public async Task<ApiResponse<string>> CreateAsync(
    DoctorRequest request,
    CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            if (!Enum.TryParse<Gender>(request.Gender, true, out var gender))
                return ApiResponse<string>.Failure(AppErrors.InvalidGender);

            if (!Enum.TryParse<StaffStatus>(request.Status, true, out var status))
                return ApiResponse<string>.Failure(AppErrors.InvalidStatus);

            if (!Enum.TryParse<MaritalStatus>(request.MaritalStatus, true, out var maritalStatus))
                return ApiResponse<string>.Failure(AppErrors.InvalidMaritalStatus);

            var doctor = new Doctor
            {
                FullName = request.FullName,
                NationalId = request.NationalId,
                DateOfBirth = request.DateOfBirth,
                Gender = gender,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,

                DepartmentId = request.DepartmentId,
                StartDate = request.StartDate,
                Degree = request.Degree,
                Notes = request.Notes,
                Price = request.Price,

                Status = status,
                MaritalStatus = maritalStatus
            };

            if (request.Photo != null)
                doctor.PhotoUrl = await _fileService.UploadFileAsync(request.Photo, "doctors");

            await _unitOfWork.Repository<Doctor>().AddAsync(doctor, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            if (request.DoctorSchedules?.Any() == true)
            {
                var schedules = request.DoctorSchedules.Select(s => new DoctorSchedule
                {
                    DoctorId = doctor.Id,
                    WeekDay = s.WeekDay,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Capacity = s.Capacity
                }).ToList();

                await _unitOfWork.Repository<DoctorSchedule>()
                    .AddRangeAsync(schedules, cancellationToken);
            }

            if (doctor.DepartmentId.HasValue)
            {
                var services = await _unitOfWork.Repository<MedicalService>()
                    .Query(x =>
                        x.DepartmentId == doctor.DepartmentId &&
                        !x.IsDeleted)
                    .ToListAsync(cancellationToken);

                var doctorServices = services.Select(s => new DoctorMedicalService
                {
                    DoctorId = doctor.Id,
                    MedicalServiceId = s.Id
                }).ToList();

                await _unitOfWork.Repository<DoctorMedicalService>()
                    .AddRangeAsync(doctorServices, cancellationToken);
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
    DoctorRequest request,
    CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetByIdAsync(id, cancellationToken);

            if (doctor == null || doctor.IsDeleted)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            if (!Enum.TryParse<Gender>(request.Gender, true, out var gender))
                return ApiResponse<string>.Failure(AppErrors.InvalidGender);

            if (!Enum.TryParse<StaffStatus>(request.Status, true, out var status))
                return ApiResponse<string>.Failure(AppErrors.InvalidStatus);

            if (!Enum.TryParse<MaritalStatus>(request.MaritalStatus, true, out var maritalStatus))
                return ApiResponse<string>.Failure(AppErrors.InvalidMaritalStatus);

            doctor.FullName = request.FullName;
            doctor.NationalId = request.NationalId;
            doctor.DateOfBirth = request.DateOfBirth;
            doctor.Gender = gender;
            doctor.Phone = request.Phone;
            doctor.Email = request.Email;
            doctor.Address = request.Address;

            doctor.DepartmentId = request.DepartmentId;
            doctor.StartDate = request.StartDate;
            doctor.Degree = request.Degree;
            doctor.Notes = request.Notes;
            doctor.Price = request.Price;

            doctor.Status = status;
            doctor.MaritalStatus = maritalStatus;

            if (request.Photo != null)
                doctor.PhotoUrl = await _fileService.UploadFileAsync(request.Photo, "doctors");

            _unitOfWork.Repository<Doctor>().Update(doctor);

            var oldServices = await _unitOfWork.Repository<DoctorMedicalService>()
            .Query(x => x.DoctorId == id && !x.IsDeleted)
            .ToListAsync(cancellationToken);

            foreach (var ms in oldServices)
            {
                ms.IsDeleted = true;
            }

            if (request.DoctorSchedules?.Any() == true)
            {
                var newSchedules = request.DoctorSchedules.Select(s => new DoctorSchedule
                {
                    DoctorId = id,
                    WeekDay = s.WeekDay,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Capacity = s.Capacity
                }).ToList();

                await _unitOfWork.Repository<DoctorSchedule>()
                    .AddRangeAsync(newSchedules, cancellationToken);
            }

            foreach (var ms in oldServices)
                ms.IsDeleted = true;

            if (doctor.DepartmentId.HasValue)
            {
                var services = await _unitOfWork.Repository<MedicalService>()
                    .Query(x =>
                        x.DepartmentId == doctor.DepartmentId &&
                        !x.IsDeleted)
                    .ToListAsync(cancellationToken);

                var doctorServices = services.Select(s => new DoctorMedicalService
                {
                    DoctorId = id,
                    MedicalServiceId = s.Id
                }).ToList();

                await _unitOfWork.Repository<DoctorMedicalService>()
                    .AddRangeAsync(doctorServices, cancellationToken);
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









    private static DoctorsResponse MapToResponse(Doctor doctor)
    {
        return new DoctorsResponse
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            NationalId = doctor.NationalId,
            DateOfBirth = doctor.DateOfBirth,
            Gender = doctor.Gender.ToString(),
            Phone = doctor.Phone,   
            Email = doctor.Email,
            Address = doctor.Address,

            DepartmentId = doctor.DepartmentId,
            DepartmentName = doctor.Department?.Name,

            StartDate = doctor.StartDate,
            Degree = doctor.Degree,
            Notes = doctor.Notes,
            Price = doctor.Price,

            Status = doctor.Status.GetArabicValue(),
            MaritalStatus = doctor.MaritalStatus.GetArabicValue(),

            PhotoUrl = doctor.PhotoUrl,

            DoctorMedicalServices = doctor.DoctorMedicalServices
                .Where(x => !x.IsDeleted && x.MedicalService != null)
                .Select(x => new DoctorMedicalServiceResponse
                {
                    Id = x.MedicalServiceId,
                    Name = x.MedicalService!.Name,
                    Price = x.MedicalService!.Price,
                    Type = x.MedicalService!.Type
                })
                .ToList(),


            DoctorSchedules = doctor.Schedules
                .Where(x => !x.IsDeleted)
                .Select(s => new DoctorScheduleResponse
                {
                    Id = s.Id,
                    WeekDay = s.WeekDay,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Capacity = s.Capacity
                })
                .ToList(),
        };
    }

}
