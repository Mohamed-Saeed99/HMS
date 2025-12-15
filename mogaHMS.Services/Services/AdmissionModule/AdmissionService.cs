using mogaHMS.Domain.Contracts.Admissions;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Admisson;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Patients;
using mogaHMS.Services.Specifications;
using mogaHMS.Services.Validators;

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

    public async Task<ApiResponse<string>> CreateAsync( CreateAdmissionRequest request,CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var patientRepo = _unitOfWork.Repository<Patient>();

            Patient? patient = null;

            if (!string.IsNullOrWhiteSpace(request.PatientNationalId))
            {
                patient = await patientRepo.Query(p => p.NationalId == request.PatientNationalId).FirstOrDefaultAsync(cancellationToken);
            }
            var hasOpenAdmission = await _unitOfWork.Repository<Admission>()
            .AnyAsync(a =>
                a.PatientId == patient.Id &&
                a.Status != AdmissionStatus.Discharged &&
                a.Status != AdmissionStatus.Deceased,
                cancellationToken);

            if (hasOpenAdmission)
                return ApiResponse<string>.Failure(AppErrors.PatientAlreadyAdmitted);


            if (patient == null)
            {
                patient = new Patient
                {
                    FullName = request.PatientName,
                    NationalId = request.PatientNationalId,
                    Phone = request.PatientPhone,
                    DateOfBirth = request.PatientBirthDate,
                    Gender = request.PatientGender,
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
                patient.Phone = request.PatientPhone;
                patient.Address = request.PatientAddress;
                patient.Gender = request.PatientGender;
                patient.LastVisitDate = DateTime.UtcNow;

                patientRepo.Update(patient);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            var bed = await _unitOfWork.Repository<Bed>().GetByIdAsync(request.BedId, cancellationToken);

            if (bed == null || bed.Status != BedStatus.Available)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            var encounterCode = await _encService.GenerateAsync(EncounterType.Inpatient, cancellationToken);

            var encounter = new Encounter
            {
                PatientId = patient.Id,
                DoctorId = request.DoctorId,
                Type = EncounterType.Inpatient,
                EncounterCode = encounterCode
            };

            await _unitOfWork.Repository<Encounter>().AddAsync(encounter, cancellationToken);

            var admission = new Admission
            {
                PatientId = patient.Id,
                DoctorId = request.DoctorId,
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

                EncounterId = encounter.Id
            };

            await _unitOfWork.Repository<Admission>().AddAsync(admission, cancellationToken);

            bed.Status = BedStatus.NotAvailable;
            _unitOfWork.Repository<Bed>().Update(bed);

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

    public async Task<ApiResponse<string>> UpdateStatusAsync(int admissionId,UpdateAdmissionStatusRequest request,CancellationToken cancellationToken = default)
    {
        var spec = new AdmissionByIdSpecification(admissionId);

        var admission = await _unitOfWork
            .Repository<Admission>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (admission == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (admission.Status == AdmissionStatus.Discharged ||
            admission.Status == AdmissionStatus.Deceased)
            return ApiResponse<string>.Failure(AppErrors.AlreadyClosed);

        if (!AdmissionStatusValidator.CanTransition(admission.Status, request.Status))
            return ApiResponse<string>.Failure(AppErrors.InvalidStatusTransition);

        admission.Status = request.Status;
        admission.Notes = request.Notes;

        if (request.Status is AdmissionStatus.Discharged
            or AdmissionStatus.LAMA
            or AdmissionStatus.Deceased)
        {
            admission.DischargeDate = request.DischargeDate ?? DateTime.UtcNow;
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
        }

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

    private static AdmissionResponse MapToResponse(Admission a)
    {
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
            PatientName = a.Patient.FullName,
            PatientPhone = a.Patient.Phone,
            PatientNationalId = a.Patient.NationalId,

            DoctorId = a.DoctorId,
            DoctorName = a.Doctor?.FullName,

            DepartmentId = a.DepartmentId,
            DepartmentName = a.Department.Name,

            RoomId = a.RoomId,
            RoomNumber = a.Room.Number,

            BedId = a.BedId,
            BedNumber = a.Bed.Number,

            PaymentMethod = a.PaymentMethod?.GetArabicValue(),

            EncounterId = a.EncounterId
        };
    }
}
