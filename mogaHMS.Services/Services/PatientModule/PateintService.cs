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

    public async Task<ApiResponse<PatientMedicalTimelineResponse>>GetPatientMedicalTimelineAsync(int patientId, CancellationToken cancellationToken = default)
    {
        var spec = new PatientMedicalTimelineSpecification(patientId);

        var patient = await _unitOfWork.Repository<Patient>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (patient == null)
            return ApiResponse<PatientMedicalTimelineResponse>
                .Failure(AppErrors.NotFound);

        var items = new List<PatientTimelineItemResponse>();

        if (patient.Admissions != null)
        {
            items.AddRange(
                patient.Admissions.Select(a => new PatientTimelineItemResponse
                {
                    Date = a.AdmissionDate,
                    Type = "Admission",
                    Title = $"دخول قسم {a.Department?.Name}",
                    Status = "تم",

                    DoctorName = a.Doctor?.FullName,
                    Diagnosis = a.HealthStatus,
                    Recommendations = a.Notes
                })
            );
        }

        if (patient.Appointments != null)
        {
            items.AddRange(
                patient.Appointments.Select(ap => new PatientTimelineItemResponse
                {
                    Date = ap.AppointmentDate ?? ap.CreatedOn,
                    Type = "Appointment",
                    Title = ap.MedicalServiceDetails.Any()
                        ? string.Join(" ، ",
                            ap.MedicalServiceDetails
                                .Where(x => x.MedicalService != null)
                                .Select(x => x.MedicalService!.Name))
                        : "كشف طبي",

                    Status = ap.Status.GetArabicValue(),
                    DoctorName = ap.Doctor?.FullName
                })
            );
        }

        if (patient.EmergencyVisits != null)
        {
            items.AddRange(
                patient.EmergencyVisits.Select(ap => new PatientTimelineItemResponse
                {
                    Date = ap.ArrivalTime,
                    Type = "Emergency",
                    Title = $"دخول طوارئ بسبب {ap.ChiefComplaint}",
                    Status = ap.Status.GetArabicValue(),
                    DoctorName = ap.Doctor?.FullName
                })
            );
        }

        if (patient.LabOrders != null)
        {
            foreach (var order in patient.LabOrders)
            {
                foreach (var result in order.Results)
                {
                    items.Add(new PatientTimelineItemResponse
                    {
                        Date = result.ResultDate,
                        Type = "Lab",
                        Title = result.MedicalServiceDetail.MedicalService.Name,
                        Status = order.Status.GetArabicValue(),

                        Diagnosis = result.Diagnosis,
                        Recommendations = result.Recommendations,

                        Attachments = result.Attachments.Select(a =>
                            new TimelineAttachmentResponse
                            {
                                Id = a.Id,
                                FileName = a.FileName,
                                FilePath = a.FilePath
                            }).ToList()
                    });
                }
            }
        }

        if (patient.RadiologyOrders != null)
        {
            foreach (var order in patient.RadiologyOrders)
            {
                foreach (var result in order.Results)
                {
                    items.Add(new PatientTimelineItemResponse
                    {
                        Date = result.ResultDate,
                        Type = "Radiology",
                        Title = result.MedicalServiceDetail.MedicalService.Name,
                        Status = order.Status.GetArabicValue(),

                        Diagnosis = result.Diagnosis,
                        Recommendations = result.Recommendations,

                        Attachments = result.Attachments.Select(a =>
                            new TimelineAttachmentResponse
                            {
                                Id = a.Id,
                                FileName = a.FileName,
                                FilePath = a.FilePath
                            }).ToList()
                    });
                }
            }
        }

        var response = new PatientMedicalTimelineResponse
        {
            Items = items
                .OrderByDescending(x => x.Date)
                .ToList()
        };

        return ApiResponse<PatientMedicalTimelineResponse>
            .Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<PatientSummaryResponse>> GetPatientsSummaryAsync(CancellationToken cancellationToken = default)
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

    public async Task<ApiResponse<PatientByPhoneResponse>> GetByPhoneAsync(string phone,CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return ApiResponse<PatientByPhoneResponse>
                .Failure(AppErrors.TransactionFailed);

        var patient = await _unitOfWork.Repository<Patient>()
            .Query(p =>
                !p.IsDeleted &&
                p.Phone != null &&
                p.Phone == phone)
            .FirstOrDefaultAsync(cancellationToken);

        if (patient == null)
            return ApiResponse<PatientByPhoneResponse>
                .Failure(AppErrors.NotFound );

        var response = new PatientByPhoneResponse
        {
            Id = patient.Id,
            FullName = patient.FullName,
            Phone = patient.Phone,
            NationalId = patient.NationalId,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender?.GetArabicValue(),
            Status = patient.Status?.GetArabicValue(),
            Address = patient.Address
        };

        return ApiResponse<PatientByPhoneResponse>
            .Success(AppErrors.Success, response);
    }

}
