using Azure;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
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
    private readonly IAccountTreeService _accountTreeService;
    private readonly ISettingsService _settingsService;
    public DoctorService(IUnitOfWork unitOfWork, IEncounterCodeGenerator encounterCodeGenerator, IFileService fileService , IAccountTreeService accountTreeService , ISettingsService settingsService)
    {
        _unitOfWork = unitOfWork;
        _encService = encounterCodeGenerator;
        _fileService = fileService;
        _accountTreeService = accountTreeService;
        _settingsService = settingsService;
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

    public async Task<ApiResponse<string>> CreateAsync(DoctorRequest request,CancellationToken cancellationToken = default)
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

            var exists = await _unitOfWork.Repository<Doctor>()
                .AnyAsync(x =>
                    !x.IsDeleted &&
                    (x.NationalId == request.NationalId || x.Phone == request.Phone),
                    cancellationToken);

            if (exists)
                return ApiResponse<string>
                    .Failure(AppErrors.DuplicateDoctor, "الطبيب مسجل بالفعل");


            var settingsResult = await _settingsService.GetAsync(cancellationToken);

            var DoctorsLiabilityAccountId = settingsResult.Result.DoctorsAccountId;

            if (DoctorsLiabilityAccountId == null)
            {
                throw new Exception("حساب الأطباء الرئيسي غير معرف في الإعدادات");
            }

            var parentAccount = await _unitOfWork.Repository<AccountTree>()
                .GetByIdAsync(DoctorsLiabilityAccountId, cancellationToken);

            if (parentAccount == null)
                throw new Exception("حساب مستحقات الأطباء غير موجود");

            var accountNumberResult = await _accountTreeService.GenerateAccountNumberAsync(DoctorsLiabilityAccountId,cancellationToken);

            var doctorAccount = new AccountTree
            {
                ParentAccountId = parentAccount.Id,
                AccountLevel = parentAccount.AccountLevel + 1,
                AccountNumber = accountNumberResult.Result,
                NameAR = $"حساب الطبيب - {request.FullName}",
                NameEN = $"Doctor - {request.FullName}",
                AccountType = AccountTypes.ListFinancialCenters,
                AccountNature = AccountNature.Credit,
                AllowPosting = true,
                IsParent = false,
                IsActive = true,
                PreDebit = 0,
                PreCredit = 0
            };

            await _unitOfWork.Repository<AccountTree>()
                .AddAsync(doctorAccount, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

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
                Status = status,
                MaritalStatus = maritalStatus,
                AccountId = doctorAccount.Id
            };

            //if (request.Photo != null)
            //    doctor.PhotoUrl = await _fileService
            //        .UploadFileAsync(request.Photo, "doctors");

            await _unitOfWork.Repository<Doctor>()
                .AddAsync(doctor, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            if (request.Percentage.HasValue)
            {
                await _unitOfWork.Repository<DoctorFinancialSetting>()
                    .AddAsync(new DoctorFinancialSetting
                    {
                        DoctorId = doctor.Id,
                        Percentage = request.Percentage.Value
                    }, cancellationToken);
            }

            if (request.DoctorSchedules?.Any() == true)
            {
                var schedules = request.DoctorSchedules
                    .Where(x => x.IsWorking)
                    .Select(s => new DoctorSchedule
                    {
                        DoctorId = doctor.Id,
                        WeekDay = s.WeekDay,
                        StartTime = s.StartTime,
                        EndTime = s.EndTime,
                        Capacity = s.Capacity
                    }).ToList();

                await _unitOfWork.Repository<DoctorSchedule>()
                    .AddRangeAsync(schedules, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
            }
            if (request.DoctorSchedules == null)
            {
                return ApiResponse<string>.Failure(
                    new ErrorModel(
                        "مواعيد الطبيب لم تصل من الواجهة (DoctorSchedules = null)",
                        AppStatusCode.Failed
                    )
                );
            }

            if (!request.DoctorSchedules.Any())
            {
                return ApiResponse<string>.Failure(
                    new ErrorModel(
                        "يجب إدخال موعد واحد على الأقل للطبيب",
                        AppStatusCode.Failed
                    )
                );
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

    public async Task<ApiResponse<string>> UpdateAsync(int id,DoctorRequest request,CancellationToken cancellationToken = default)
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

            doctor.Status = status;
            doctor.MaritalStatus = maritalStatus;

            //if (request.Photo != null)
            //    doctor.PhotoUrl = await _fileService.UploadFileAsync(request.Photo, "doctors");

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

    public async Task<ApiResponse<DoctorFinancialSummaryResponse>> GetDoctorFinancialSummaryAsync( int doctorId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
    {
        var doctor = await _unitOfWork.Repository<Doctor>()
            .Query(d => d.Id == doctorId && !d.IsDeleted)
            .Include(d => d.Department)
            .FirstOrDefaultAsync(cancellationToken);

        if (doctor == null)
            return ApiResponse<DoctorFinancialSummaryResponse>
                .Failure(AppErrors.NotFound);

        var setting = await _unitOfWork.Repository<DoctorFinancialSetting>()
            .Query(x => x.DoctorId == doctorId && !x.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (setting == null)
            return ApiResponse<DoctorFinancialSummaryResponse>
                .Failure(AppErrors.NotFound);

        var percentage = setting.Percentage / 100m;

        var servicesQuery = _unitOfWork.Repository<ShiftMedicalService>()
            .Query(x => x.DoctorId == doctorId);

        if (from.HasValue)
            servicesQuery = servicesQuery.Where(x => x.CreatedOn >= from.Value);

        if (to.HasValue)
            servicesQuery = servicesQuery.Where(x => x.CreatedOn <= to.Value);

        var totalServicesCount = await servicesQuery.CountAsync(cancellationToken);

        var grossRevenue =
            await servicesQuery.SumAsync(x => (decimal?)x.TotalPrice, cancellationToken)
            ?? 0m;

        var expensesQuery = _unitOfWork.Repository<DoctorFinancialTransaction>()
            .Query(x =>
                x.DoctorId == doctorId &&
                x.Type == DoctorTransactionType.MaterialExpense);

        if (from.HasValue)
            expensesQuery = expensesQuery.Where(x => x.Date >= from.Value);

        if (to.HasValue)
            expensesQuery = expensesQuery.Where(x => x.Date <= to.Value);

        var expenses =
            await expensesQuery.SumAsync(x => (decimal?)x.Amount, cancellationToken)
            ?? 0m;

        var netRevenue = grossRevenue - expenses;
        if (netRevenue < 0) netRevenue = 0;

        var doctorShare = netRevenue * percentage;
        var hospitalShare = netRevenue - doctorShare;

        return ApiResponse<DoctorFinancialSummaryResponse>.Success(
            AppErrors.Success,
            new DoctorFinancialSummaryResponse
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.FullName,
                DepartmentName = doctor.Department?.Name,

                FromDate = from,
                ToDate = to,

                TotalServicesCount = totalServicesCount,

                GrossRevenue = grossRevenue,
                Expenses = expenses,
                NetRevenue = netRevenue,

                DoctorPercentage = setting.Percentage,
                DoctorShare = doctorShare,
                HospitalShare = hospitalShare
            });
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

            Status = doctor.Status.GetArabicValue(),
            MaritalStatus = doctor.MaritalStatus.GetArabicValue(),

            PhotoUrl = doctor.PhotoUrl,
            Percentage = doctor.FinancialSetting != null? doctor.FinancialSetting.Percentage: 0m,
            DoctorMedicalServices = doctor.DoctorMedicalServices
                .Where(x => !x.IsDeleted && x.MedicalService != null)
                .Select(x => new DoctorMedicalServiceResponse
                {
                    Id = x.MedicalServiceId,
                    Name = x.MedicalService!.Name,
                    Price = x.MedicalService!.Price,
                    //Type = x.MedicalService!.Type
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
