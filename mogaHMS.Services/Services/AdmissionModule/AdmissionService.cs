using mogaHMS.Domain.Contracts.Admissions;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Admisson;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Patients;
using mogaHMS.Services.Specifications;
using mogaHMS.Services.Validators;
using System.Runtime.InteropServices;

namespace mogaHMS.Services.Services.AdmissionModule;

public class AdmissionService : IAdmissionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encService;
    public AdmissionService(IUnitOfWork unitOfWork , IEncounterCodeGenerator encounterCodeGenerator)
    {
        _unitOfWork = unitOfWork;
        _encService = encounterCodeGenerator;
    }

    public async Task<ApiResponse<PagedResponse<AdmissionResponse>>> GetAllAsync( SearchRequest request, CancellationToken cancellationToken = default)
    {
        var spec = new AdmissionSpecification(request);
        var countSpec = new AdmissionSpecification(request);
        countSpec.DisablePagination();

        var admissions = await _unitOfWork.Repository<Admission>().ListAsync(spec, cancellationToken);

        var totalCount = await _unitOfWork.Repository<Admission>().CountBySpecAsync(countSpec, cancellationToken);

        var response = admissions.Select(MapToResponse).ToList();

        return ApiResponse<PagedResponse<AdmissionResponse>>
            .Success(AppErrors.Success,
                new PagedResponse<AdmissionResponse>(
                    response, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<ApiResponse<AdmissionResponse>> GetByIdAsync(int id,CancellationToken cancellationToken = default)
    {
        var spec = new AdmissionSpecification(id);

        var admission = await _unitOfWork.Repository<Admission>().GetEntityWithSpecAsync(spec, cancellationToken);

        if (admission == null)
            return ApiResponse<AdmissionResponse>.Failure(AppErrors.NotFound);

        return ApiResponse<AdmissionResponse>.Success(AppErrors.Success, MapToResponse(admission));
    }

    public async Task<ApiResponse<string>> CreateAsync( CreateAdmissionRequest request, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var patientRepo = _unitOfWork.Repository<Patient>();

            if (string.IsNullOrWhiteSpace(request.PatientNationalId) &&
                string.IsNullOrWhiteSpace(request.PatientPhone))
            {
                return ApiResponse<string>
                    .Failure(AppErrors.TransactionFailed);
            }

            Patient? patient = null;

            if (!string.IsNullOrWhiteSpace(request.PatientNationalId))
            {
                patient = await patientRepo
                    .Query(p => p.NationalId == request.PatientNationalId)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (patient == null && !string.IsNullOrWhiteSpace(request.PatientPhone))
            {
                patient = await patientRepo
                    .Query(p => p.Phone == request.PatientPhone)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (patient != null)
            {
                var hasOpenAdmission = await _unitOfWork.Repository<Admission>()
                    .AnyAsync(a =>
                        a.PatientId == patient.Id &&
                        a.Status != AdmissionStatus.Discharged &&
                        a.Status != AdmissionStatus.Deceased,
                        cancellationToken);

                if (hasOpenAdmission)
                    return ApiResponse<string>
                        .Failure(AppErrors.PatientAlreadyAdmitted);
            }

            if (patient == null)
            {
                patient = new Patient
                {
                    FullName = request.PatientName,
                    NationalId = request.PatientNationalId,
                    Phone = request.PatientPhone,
                    Gender = request.PatientGender,
                    DateOfBirth = request.PatientBirthDate,
                    Address = request.PatientAddress,

                    EmergencyContact01 = request.EmergencyContact01,
                    EmergencyPhone01 = request.EmergencyPhone01,
                    EmergencyContact02 = request.EmergencyContact02,
                    EmergencyPhone02 = request.EmergencyPhone02,

                    InsuranceCompanyId = request.InsuranceCompanyId,
                    InsuranceCategoryId = request.InsuranceCategoryId,
                    InsuranceNumber = request.InsuranceNumber,

                    Status = PatientStatus.Active,
                    LastVisitDate = DateTime.UtcNow
                };

                await patientRepo.AddAsync(patient, cancellationToken);
            }
            else
            {
                patient.FullName = request.PatientName;
                patient.Address = request.PatientAddress;
                patient.Gender = request.PatientGender;
                patient.LastVisitDate = DateTime.UtcNow;

                if (string.IsNullOrWhiteSpace(patient.NationalId))
                    patient.NationalId = request.PatientNationalId;

                if (string.IsNullOrWhiteSpace(patient.Phone))
                    patient.Phone = request.PatientPhone;

                patientRepo.Update(patient);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            var bedRepo = _unitOfWork.Repository<Bed>();
            var bed = await bedRepo.GetByIdAsync(request.BedId, cancellationToken);

            if (bed == null || bed.Status != BedStatus.Available)
                return ApiResponse<string>.Failure(AppErrors.BedNotAvailable);

            var encounterCode =
                await _encService.GenerateAsync(EncounterType.Inpatient, cancellationToken);

            var encounter = new Encounter
            {
                PatientId = patient.Id,
                DoctorId = null,
                Type = EncounterType.Inpatient,
                EncounterCode = encounterCode
            };

            await _unitOfWork.Repository<Encounter>()
                .AddAsync(encounter, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            var admission = new Admission
            {
                PatientId = patient.Id,
                DoctorId = null,
                DepartmentId = request.DepartmentId,
                RoomId = request.RoomId,
                BedId = request.BedId,

                AdmissionType = request.AdmissionType,
                PaymentMethod = request.PaymentMethod,

                InitialDiagnosis = request.InitialDiagnosis,
                HealthStatus = request.HealthStatus,
                Notes = request.Notes,

                HasCompanion = request.HasCompanion,
                CompanionName = request.CompanionName,
                CompanionPhone = request.CompanionPhone,
                CompanionNationalId = request.CompanionNationalId,

                Status = AdmissionStatus.Admitted,
                EncounterId = encounter.Id
            };

            await _unitOfWork.Repository<Admission>()
                .AddAsync(admission, cancellationToken);

            bed.Status = BedStatus.NotAvailable;
            bedRepo.Update(bed);

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }


    public async Task<ApiResponse<string>> AssignDoctorAsync(int admissionId,
    AssignDoctorToAdmissionRequest request,
    CancellationToken cancellationToken = default)
    {
        var admission = await _unitOfWork.Repository<Admission>()
            .GetByIdAsync(admissionId, cancellationToken);

        if (admission == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        admission.DoctorId = request.DoctorId;
        _unitOfWork.Repository<Admission>().Update(admission);

        await _unitOfWork.CompleteAsync(cancellationToken);
        return ApiResponse<string>.Success(AppErrors.Success);
    }

    public async Task<ApiResponse<string>> AddServiceAsync(int admissionId,
        AddAdmissionServiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var admission = await _unitOfWork.Repository<Admission>()
            .GetByIdAsync(admissionId, cancellationToken);

        if (admission == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (admission.Status is AdmissionStatus.Discharged or AdmissionStatus.Deceased)
            return ApiResponse<string>.Failure(AppErrors.AlreadyClosed);

        var medicalService = await _unitOfWork.Repository<MedicalService>()
            .GetByIdAsync(request.MedicalServiceId, cancellationToken);

        if (medicalService == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        var charge = new AdmissionCharge
        {
            AdmissionId = admission.Id,
            MedicalServiceId = medicalService.Id,
            Description = medicalService.Name,
            Price = medicalService.Price ?? 0,
            DoctorId = request.DoctorId ?? null
        };

        await _unitOfWork.Repository<AdmissionCharge>()
            .AddAsync(charge, cancellationToken);

        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success);
    }


    public async Task<ApiResponse<string>> DischargeAsync(int admissionId,
        DischargeAdmissionRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var spec = new AdmissionByIdSpecification(admissionId);

            var admission = await _unitOfWork.Repository<Admission>()
                .GetEntityWithSpecAsync(spec, cancellationToken);

            if (admission == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            if (admission.Status is AdmissionStatus.Discharged or AdmissionStatus.Deceased)
                return ApiResponse<string>.Failure(AppErrors.AlreadyClosed);

            admission.Status = AdmissionStatus.Discharged;
            admission.DischargeDate = DateTime.UtcNow;
            admission.DischargeSummary = request.DischargeSummary;

            if (admission.Bed != null)
            {
                admission.Bed.Status = BedStatus.Available;
                _unitOfWork.Repository<Bed>().Update(admission.Bed);
            }

            if (admission.Encounter != null)
            {
                admission.Encounter.Status = EncounterStatus.Closed;
                admission.Encounter.EndDate = DateTime.UtcNow;
                _unitOfWork.Repository<Encounter>().Update(admission.Encounter);
            }
            
            var room = admission.Room
                ?? await _unitOfWork.Repository<Room>()
                    .GetByIdAsync(admission.RoomId, cancellationToken);

            var days =
                (admission.DischargeDate.Value.Date - admission.AdmissionDate.Date).Days;

            if (days <= 0) days = 1;

            var roomCharge = new AdmissionCharge
            {
                AdmissionId = admission.Id,
                Description = $"إقامة غرفة رقم {room.Number} ({days} أيام)",
                Price = room.DailyPrice * days
            };

            await _unitOfWork.Repository<AdmissionCharge>()
                .AddAsync(roomCharge, cancellationToken);

            _unitOfWork.Repository<Admission>().Update(admission);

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


    public async Task<ApiResponse<string>> UpdateStatusAsync(
    int admissionId,
    UpdateAdmissionStatusRequest request,
    CancellationToken cancellationToken = default)
    {
        var spec = new AdmissionByIdSpecification(admissionId);

        var admission = await _unitOfWork
            .Repository<Admission>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (admission == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (admission.Status is AdmissionStatus.Discharged or AdmissionStatus.Deceased)
            return ApiResponse<string>.Failure(AppErrors.AlreadyClosed);

        if (request.Status is AdmissionStatus.Discharged
            or AdmissionStatus.LAMA
            or AdmissionStatus.Deceased)
            return ApiResponse<string>.Failure(AppErrors.UseDischargeEndpoint);

        if (!AdmissionStatusValidator.CanTransition(admission.Status, request.Status))
            return ApiResponse<string>.Failure(AppErrors.InvalidStatusTransition);

        admission.Status = request.Status;
        admission.Notes = request.Notes;

        _unitOfWork.Repository<Admission>().Update(admission);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
    }


    public async Task<ApiResponse<string>> CreateFromEmergencyAsync(CreateAdmissionFromEmergencyRequest request,CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var emergencySpec = new EmergencyByIdSpecification(request.EmergencyVisitId);
            var emergency = await _unitOfWork.Repository<EmergencyVisit>()
                .GetEntityWithSpecAsync(emergencySpec, cancellationToken);

            if (emergency == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            if (emergency.Status != EmergencyStatus.Admitted)
                return ApiResponse<string>.Failure(AppErrors.InvalidStatus);

            if (emergency.EncounterId == null)
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

            var bed = await _unitOfWork.Repository<Bed>()
                .GetByIdAsync(request.BedId, cancellationToken);

            if (bed == null || bed.Status != BedStatus.Available)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            var admission = new Admission
            {
                PatientId = emergency.PatientId,
                DoctorId = request.DoctorId,
                DepartmentId = request.DepartmentId,
                RoomId = request.RoomId,
                BedId = request.BedId,

                AdmissionType = request.AdmissionType,
                PaymentMethod = request.PaymentMethod,

                InitialDiagnosis = request.InitialDiagnosis ?? emergency.ChiefComplaint,
                HealthStatus = request.HealthStatus,
                Notes = request.Notes,

                HasCompanion = request.HasCompanion,
                CompanionName = request.CompanionName,
                CompanionPhone = request.CompanionPhone,
                CompanionNationalId = request.CompanionNationalId,

                EncounterId = emergency.EncounterId
            };

            await _unitOfWork.Repository<Admission>()
                .AddAsync(admission, cancellationToken);

            emergency.AdmissionId = admission.Id;
            emergency.LastStatusUpdate = DateTime.UtcNow;

            _unitOfWork.Repository<EmergencyVisit>().Update(emergency);

            bed.Status = BedStatus.NotAvailable;
            _unitOfWork.Repository<Bed>().Update(bed);

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }
    public async Task<ApiResponse<AdmissionSummaryResponse>> GetSummaryAsync(
    CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;

        var currentInpatients = await _unitOfWork.Repository<Admission>()
            .CountAsync(a =>
                a.Status != AdmissionStatus.Discharged &&
                a.Status != AdmissionStatus.Deceased,
                cancellationToken);

        var totalBeds = await _unitOfWork.Repository<Bed>()
            .CountAsync(b => !b.IsDeleted, cancellationToken);

        var occupiedBeds = await _unitOfWork.Repository<Bed>()
            .CountAsync(b => b.Status == BedStatus.NotAvailable, cancellationToken);

        var occupancyRate = totalBeds == 0
            ? 0
            : Math.Round((decimal)occupiedBeds / totalBeds * 100, 2);

        var admissionsToday = await _unitOfWork.Repository<Admission>()
            .CountAsync(a => a.AdmissionDate.Date == today, cancellationToken);

        var dischargesToday = await _unitOfWork.Repository<Admission>()
            .CountAsync(a =>
                a.DischargeDate.HasValue &&
                a.DischargeDate.Value.Date == today,
                cancellationToken);

        var criticalCases = await _unitOfWork.Repository<Admission>()
            .CountAsync(a =>
                a.Status == AdmissionStatus.InICU,
                cancellationToken);

        var losList = await _unitOfWork.Repository<Admission>()
            .Query(a =>
                a.Status == AdmissionStatus.Discharged &&
                a.DischargeDate.HasValue)
            .Select(a =>
                EF.Functions.DateDiffDay(a.AdmissionDate, a.DischargeDate!.Value))
            .ToListAsync(cancellationToken);

        var avgLos = losList.Any()
            ? Math.Round((decimal)losList.Average(), 2)
            : 0;

        var response = new AdmissionSummaryResponse
        {
            CurrentInpatients = currentInpatients,
            BedOccupancyCount = occupiedBeds,
            BedOccupancyRate = occupancyRate,
            AdmissionsToday = admissionsToday,
            DischargesToday = dischargesToday,
            CriticalCases = criticalCases,
            AvgLengthOfStay = avgLos
        };

        return ApiResponse<AdmissionSummaryResponse>
            .Success(AppErrors.Success, response);
    }

    private static AdmissionResponse MapToResponse(Admission a)
    {
        var charges = a.Charges?
            .Select(c => new AdmissionChargeResponse
            {
                Id = c.Id,
                MedicalServiceId = c.MedicalServiceId,
                MedicalServiceName = c.MedicalService?.Name,
                Description = c.Description,
                Price = c.Price,
                DoctorId = c.DoctorId,
                DoctorName = c.Doctor?.FullName,
                CreatedOn = c.CreatedOn
            })
            .ToList() ?? new List<AdmissionChargeResponse>();

        return new AdmissionResponse
        {
            Id = a.Id,
            AdmissionDate = a.AdmissionDate,
            DischargeDate = a.DischargeDate,

            Status = a.Status.GetArabicValue(),
            AdmissionType = a.AdmissionType.GetArabicValue(),

            InitialDiagnosis = a.InitialDiagnosis,
            HealthStatus = a.HealthStatus,
            Notes = a.Notes,

            HasCompanion = a.HasCompanion,
            CompanionName = a.CompanionName,
            CompanionPhone = a.CompanionPhone,
            CompanionNationalId = a.CompanionNationalId,

            PatientId = a.PatientId,
            PatientName = a.Patient?.FullName,
            PatientPhone = a.Patient?.Phone,
            PatientNationalId = a.Patient?.NationalId,

            DoctorId = a.DoctorId,
            DoctorName = a.Doctor?.FullName,

            DepartmentId = a.DepartmentId,
            DepartmentName = a.Department?.Name,

            WardId = a.Room?.WardId,
            WardNumber = a.Room?.Ward?.Name,

            RoomId = a.RoomId,
            RoomNumber = a.Room?.Number,

            BedId = a.BedId,
            BedNumber = a.Bed?.Number,

            PaymentMethod = a.PaymentMethod?.GetArabicValue(),

            EncounterId = a.EncounterId,

            Charges = charges,
            TotalPrice = charges.Sum(c => c.Price),
            TotalDoctorAmount = charges
                .Where(c => c.DoctorId.HasValue)
                .Sum(c => c.Price)
        };
    }
}