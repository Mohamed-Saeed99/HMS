using mogaHMS.Domain.Contracts.Patients;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Patients;
using mogaHMS.Services.Specifications;

namespace mogaHMS.Services.Services.PatientModule;

public class PatientService : IPatientService
{
    private readonly IUnitOfWork _unitOfWork;

    public PatientService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<PagedResponse<PatientListResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        var spec = new PatientSpecification(request);
        var countSpec = new PatientSpecification(request);
        countSpec.DisablePagination();
        var patients = await _unitOfWork.Repository<Patient>().ListAsync(spec, cancellationToken);
        var totalCount = await _unitOfWork.Repository<Patient>().CountBySpecAsync(countSpec, cancellationToken);

        var response = patients.Select(p => new PatientListResponse
        {
            Id = p.Id,
            FullName = p.FullName,
            Phone = p.Phone,
            NationalId = p.NationalId,
            DateOfBirth = p.DateOfBirth,
            Gender = p.Gender?.GetArabicValue(),
            Status = p.Status?.GetArabicValue()
        }).ToList();

        var pagedResponse = new PagedResponse<PatientListResponse>(response, totalCount, request.PageNumber, request.PageSize);

        return ApiResponse<PagedResponse<PatientListResponse>>.Success(AppErrors.Success, pagedResponse);
    }

    public async Task<ApiResponse<PatientDetailsResponse>> GetByIdAsync(int id ,CancellationToken cancellationToken = default)
    {
        var spec = new PatientSpecification(id);
        var patient = await _unitOfWork.Repository<Patient>().GetEntityWithSpecAsync(spec, cancellationToken);
        if (patient == null)
            return ApiResponse<PatientDetailsResponse>.Failure(AppErrors.NotFound);

        var response = new PatientDetailsResponse
        {
            Id = patient.Id,
            FullName = patient.FullName,
            DateOfBirth = patient.DateOfBirth,
            NationalId = patient.NationalId,
            Phone = patient.Phone,
            Nation = patient.Nation,
            Address = patient.Address,
            Gender = patient.Gender?.GetArabicValue(),
            Status = patient.Status?.GetArabicValue(),
            InsuranceCompany = patient.InsuranceCompany?.Name,
            InsuranceCategory = patient.InsuranceCategory?.Name,
        };

        return ApiResponse<PatientDetailsResponse>.Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<PatientMedicalTimelineResponse>>
    GetPatientMedicalTimelineAsync(int id, CancellationToken cancellationToken = default)
    {
        var spec = new PatientMedicalTimelineSpecification(id);

        var patient = await _unitOfWork.Repository<Patient>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (patient == null)
            return ApiResponse<PatientMedicalTimelineResponse>
                .Failure(AppErrors.NotFound);

        var response = new PatientMedicalTimelineResponse
        {
            Admissions = patient.Admissions.Select(a => new PatientAdmissionResponse
            {
                AdmissionDate = a.AdmissionDate,
                DepartmentName = a.Department?.Name,
                DoctorName = a.Doctor?.FullName,
                RoomNumber = a.Room?.Number,
                BedNumber = a.Bed?.Number,
                HealthStatus = a.HealthStatus,
                Notes = a.Notes
            }).ToList(),

            Appointments = patient.Appointments.Select(ap =>
            {
                var serviceNames = ap.MedicalServiceDetails
                    .Where(ms => ms.MedicalService != null)
                    .Select(ms => ms.MedicalService!.Name)
                    .ToList();

                return new PatientAppointmentResponse
                {
                    AppointmentId = ap.Id,
                    AppointmentDate = ap.AppointmentDate,
                    DoctorName = ap.Doctor?.FullName,
                    MedicalServiceName = serviceNames.Any()? string.Join(" ، ", serviceNames): "—",
                    Status = ap.Status.GetArabicValue(),
                    Type = ap.Type.GetArabicValue()
                };
            }).ToList()
        };

        return ApiResponse<PatientMedicalTimelineResponse>
            .Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<PatientSummaryResponse>> GetPatientsSummaryAsync(
    CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;

        var totalPatients = await _unitOfWork.Repository<Patient>()
            .CountAsync(p => !p.IsDeleted, cancellationToken);

        var outpatient = await _unitOfWork.Repository<Appointment>()
            .CountAsync(a =>
                !a.IsDeleted,
                cancellationToken);

        var inpatients = await _unitOfWork.Repository<Admission>()
            .CountAsync(a =>
                !a.IsDeleted ,
                cancellationToken);

        var emergencyToday = await _unitOfWork.Repository<EmergencyVisit>()
            .CountAsync(e =>
                !e.IsDeleted &&
                e.ArrivalTime.Date == today,
                cancellationToken);

        var labOrdersToday = await _unitOfWork.Repository<LabOrder>()
            .CountAsync(l =>
                !l.IsDeleted &&
                l.CreatedOn.Date == today,
                cancellationToken);

        var radiologyToday = await _unitOfWork.Repository<RadiologyOrder>()
            .CountAsync(r =>
                !r.IsDeleted &&
                r.CreatedOn.Date == today,
                cancellationToken);

        var response = new PatientSummaryResponse
        {
            TotalPatients = totalPatients,
            Outpatients = outpatient,
            Inpatients = inpatients,
            EmergencyToday = emergencyToday,
            LabOrdersToday = labOrdersToday,
            RadiologyOrdersToday = radiologyToday
        };

        return ApiResponse<PatientSummaryResponse>
            .Success(AppErrors.Success, response);
    }
}
