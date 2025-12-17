using mogaHMS.Domain.Contracts.Emergency;
using mogaHMS.Domain.Interfaces.Emergency;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Services.Services.EncGeneratorFunction;
using mogaHMS.Services.Specifications;
using mogaHMS.Services.Validators;

namespace mogaHMS.Services.Services.EmergencyModule;

public class EmergencyService : IEmergencyService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encService;
    public EmergencyService(IUnitOfWork unitOfWork, IEncounterCodeGenerator encounterCodeGenerator)
    {
        _unitOfWork = unitOfWork;
        _encService = encounterCodeGenerator;
    }

    public async Task<ApiResponse<string>> CreateAsync(
        EmergencyVisitCreateDto request,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var patientRepo = _unitOfWork.Repository<Patient>();

            var patient = !string.IsNullOrWhiteSpace(request.PatientName)
                ? await patientRepo.Query(p => p.FullName == request.PatientName)
                    .FirstOrDefaultAsync(cancellationToken)
                : null;

            if (patient == null)
            {
                patient = new Patient
                {
                    FullName = request.PatientName,
                    Phone = request.Phone,
                    Gender = request.Gender,
                    Status = PatientStatus.Active,
                    LastVisitDate = DateTime.UtcNow
                };

                await patientRepo.AddAsync(patient, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
            }

            var encounterCode = await _encService
                .GenerateAsync(EncounterType.Emergency, cancellationToken);

            var encounter = new Encounter
            {
                PatientId = patient.Id,
                Type = EncounterType.Emergency,
                EncounterCode = encounterCode
            };

            await _unitOfWork.Repository<Encounter>()
                .AddAsync(encounter, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);
            var visit = new EmergencyVisit
            {
                PatientId = patient.Id,
                EncounterId = encounter.Id,
                ChiefComplaint = request.ChiefComplaint,
                CompanionName = request.CompanionName,
                CompanionPhone = request.CompanionPhone,
                CompanionNationalId = request.CompanionNationalId,
                Status = EmergencyStatus.Waiting
            };

            await _unitOfWork.Repository<EmergencyVisit>()
                .AddAsync(visit, cancellationToken);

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

    public async Task<ApiResponse<string>> AddTriageAsync(int emergencyId, EmergencyTriageDto request, CancellationToken cancellationToken)
    {
        var spec = new EmergencyByIdSpecification(emergencyId);
        var visit = await _unitOfWork.Repository<EmergencyVisit>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (visit == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (visit.Status != EmergencyStatus.Waiting)
            return ApiResponse<string>.Failure(AppErrors.InvalidStatus);

        visit.Severity = request.Severity;
        visit.BloodPressure = request.BloodPressure;
        visit.HeartRate = request.HeartRate;
        visit.RespiratoryRate = request.RespiratoryRate;
        visit.Temperature = request.Temperature;
        visit.OxygenSaturation = request.OxygenSaturation;
        visit.PainScore = request.PainScore;
        visit.Allergies = request.Allergies;

        visit.Status = EmergencyStatus.UnderTriage;

        _unitOfWork.Repository<EmergencyVisit>().Update(visit);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
    }

    public async Task<ApiResponse<string>> AssignDoctorAsync( int emergencyId, EmergencyAssignDoctor request, CancellationToken cancellationToken)
    {
        var visit = await _unitOfWork.Repository<EmergencyVisit>()
            .GetByIdAsync(emergencyId, cancellationToken);

        if (visit == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (!EmergencyStatusValidator.CanTransition(visit.Status,EmergencyStatus.UnderAssessment))
        {
            return ApiResponse<string>.Failure(AppErrors.InvalidStatusTransition);
        }

        visit.DoctorId = request.DoctorId;
        visit.Status = EmergencyStatus.UnderAssessment;

        _unitOfWork.Repository<EmergencyVisit>().Update(visit);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
    }

    public async Task<ApiResponse<string>> UpdateStatusAsync(int emergencyId, UpdateEmergencyStatusRequest request, CancellationToken cancellationToken)
    {
        var spec = new EmergencyByIdSpecification(emergencyId);
        var visit = await _unitOfWork.Repository<EmergencyVisit>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (visit == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (!EmergencyStatusValidator.CanTransition(visit.Status, request.Status))
            return ApiResponse<string>.Failure(AppErrors.InvalidStatusTransition);

        visit.Status = request.Status;

        if (request.Status is EmergencyStatus.Discharged or EmergencyStatus.Admitted or EmergencyStatus.Transferred)
        {
            visit.DischargeTime = DateTime.UtcNow;

            if (visit.Encounter != null)
            {
                visit.Encounter.Status = EncounterStatus.Closed;
                visit.Encounter.EndDate = DateTime.UtcNow;
                _unitOfWork.Repository<Encounter>().Update(visit.Encounter);
            }
        }


        _unitOfWork.Repository<EmergencyVisit>().Update(visit);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
    }

    public async Task<ApiResponse<EmergencyVisitResponseDto>> GetByIdAsync(
    int id,
    CancellationToken cancellationToken)
    {
        var spec = new EmergencyByIdSpecification(id);
        var visit = await _unitOfWork.Repository<EmergencyVisit>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (visit == null)
            return ApiResponse<EmergencyVisitResponseDto>.Failure(AppErrors.NotFound);

        return ApiResponse<EmergencyVisitResponseDto>
            .Success(AppErrors.Success, MapToResponse(visit));
    }

    public async Task<ApiResponse<IReadOnlyList<EmergencyVisitResponseDto>>> GetActiveAsync(
    CancellationToken cancellationToken)
    {
        var spec = new EmergencyActiveSpecification();
        var visits = await _unitOfWork.Repository<EmergencyVisit>()
            .ListAsync(spec, cancellationToken);

        return ApiResponse<IReadOnlyList<EmergencyVisitResponseDto>>
            .Success(AppErrors.Success, visits.Select(MapToResponse).ToList());
    }
    public async Task<ApiResponse<EmergencySummaryResponse>> GetEmergencySummaryAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var repo = _unitOfWork.Repository<EmergencyVisit>();

            var today = DateTime.UtcNow.Date;

            var visits = await repo.Query()
                .Where(x => !x.IsDeleted)
                .ToListAsync(cancellationToken);

            var waiting = visits.Count(x => x.Status == EmergencyStatus.Waiting);
            var underTriage = visits.Count(x => x.Status == EmergencyStatus.UnderTriage);
            var underAssessment = visits.Count(x => x.Status == EmergencyStatus.UnderAssessment);
            var underTreatment = visits.Count(x => x.Status == EmergencyStatus.UnderTreatment);

            var waitedVisits = visits
                .Where(x => x.LastStatusUpdate.HasValue)
                .Select(x => (x.LastStatusUpdate.Value - x.ArrivalTime).TotalMinutes);

            var avgWait = waitedVisits.Any()
                ? waitedVisits.Average()
                : 0;

            var stayedVisits = visits
                .Where(x => x.DischargeTime.HasValue)
                .Select(x => (x.DischargeTime.Value - x.ArrivalTime).TotalMinutes);

            var avgStay = stayedVisits.Any()
                ? stayedVisits.Average()
                : 0;

            var todayVisits = visits
                .Where(x => x.ArrivalTime.Date == today);

            var todayTotal = todayVisits.Count();

            var admittedToday = todayVisits.Count(x =>
                x.Status == EmergencyStatus.Admitted &&
                x.AdmissionId.HasValue);

            var response = new EmergencySummaryResponse
            {
                Waiting = waiting,
                UnderTriage = underTriage,
                UnderAssessment = underAssessment,
                UnderTreatment = underTreatment,
                AvgWaitMinutes = Math.Round(avgWait, 1),
                AvgStayMinutes = Math.Round(avgStay, 1),
                //TodayTotal = todayTotal,
                //AdmittedToday = admittedToday
            };

            return ApiResponse<EmergencySummaryResponse>.Success(AppErrors.Success,response);
        }
        catch (Exception)
        {
            return ApiResponse<EmergencySummaryResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    private static EmergencyVisitResponseDto MapToResponse(EmergencyVisit v)
    {
        return new EmergencyVisitResponseDto
        {
            Id = v.Id,
            EncounterCode = v.Encounter!.EncounterCode,
            PatientId = v.PatientId,
            PatientName = v.Patient.FullName,
            Status = v.Status,
            Severity = v.Severity,
            ChiefComplaint = v.ChiefComplaint,
            ArrivalTime = v.ArrivalTime,
            DischargeTime = v.DischargeTime,
            DoctorName = v.Doctor?.FullName,
            BloodPressure = v.BloodPressure,
            HeartRate = v.HeartRate,
            RespiratoryRate = v.RespiratoryRate,
            Temperature = v.Temperature,
            OxygenSaturation = v.OxygenSaturation,
            PainScore = v.PainScore,
            Allergies = v.Allergies,
            CompanionName = v.CompanionName,
            CompanionPhone = v.CompanionPhone,
            CompanionNationalId = v.CompanionNationalId,
        };
    }

}
