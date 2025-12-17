using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Contracts.Radiology;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Radiology;
using mogaHMS.Services.Specifications;

namespace mogaHMS.Services.Services.RaiologyModule;

public class RadiologyService : IRadiologyOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encounterCodeGenerator;

    public RadiologyService(
        IUnitOfWork unitOfWork,
        IEncounterCodeGenerator encounterCodeGenerator)
    {
        _unitOfWork = unitOfWork;
        _encounterCodeGenerator = encounterCodeGenerator;
    }

    public async Task<ApiResponse<RadiologyOrderResponse>> CreateAsync(
        CreateRadiologyOrderRequest request,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // =========================
            // 1️⃣ Get or Create Patient
            // =========================
            var patientRepo = _unitOfWork.Repository<Patient>();

            var patient = await patientRepo.Query(p => p.Phone == request.PatientPhone)
                .FirstOrDefaultAsync(cancellationToken);

            if (patient == null)
            {
                patient = new Patient
                {
                    FullName = request.PatientName,
                    Phone = request.PatientPhone,
                    Gender = request.Gender,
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
                patient.Gender = request.Gender;
                patient.InsuranceCompanyId = request.InsuranceCompanyId;
                patient.InsuranceCategoryId = request.InsuranceCategoryId;
                patient.InsuranceNumber = request.InsuranceNumber;
                patient.LastVisitDate = DateTime.UtcNow;

                patientRepo.Update(patient);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            // =========================
            // 2️⃣ Validate Services
            // =========================
            if (!request.MedicalServiceIds.Any())
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<RadiologyOrderResponse>.Failure(AppErrors.InvalidInput);
            }

            // =========================
            // 3️⃣ Create Diagnostic Encounter
            // =========================
            var encounterCode = await _encounterCodeGenerator
                .GenerateAsync(EncounterType.Diagnostic, cancellationToken);

            var encounter = new Encounter
            {
                PatientId = patient.Id,
                Type = EncounterType.Diagnostic,
                EncounterCode = encounterCode
            };

            await _unitOfWork.Repository<Encounter>()
                .AddAsync(encounter, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            // =========================
            // 4️⃣ Generate Daily Radiology Number
            // =========================
            var today = DateTime.UtcNow.Date;

            var number = await _unitOfWork.Repository<RadiologyOrder>()
                .Query(r =>
                    !r.IsDeleted &&
                    r.CreatedOn.Date == today)
                .CountAsync(cancellationToken) + 1;

            // =========================
            // 5️⃣ Create Radiology Order
            // =========================
            var order = new RadiologyOrder
            {
                PatientId = patient.Id,
                EncounterId = encounter.Id,
                AppointmentRadiologyNumber = number,
                Status = RadiologyStatus.Pending,
                PaymentMethod = request.PaymentMethod
            };

            await _unitOfWork.Repository<RadiologyOrder>()
                .AddAsync(order, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            // =========================
            // 6️⃣ Create MedicalServiceDetails
            // =========================
            var details = request.MedicalServiceIds.Select(id =>
                new MedicalServiceDetail
                {
                    MedicalServiceId = id,
                    EncounterId = encounter.Id,
                    ServiceDate = DateTime.UtcNow,
                    RadiologyOrder = order
                }).ToList();

            await _unitOfWork.Repository<MedicalServiceDetail>()
                .AddRangeAsync(details, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<RadiologyOrderResponse>.Success(
                AppErrors.AddSuccess,
                new RadiologyOrderResponse
                {
                    Id = order.Id,
                    RadiologyNumber = order.AppointmentRadiologyNumber,
                    PatientName = patient.FullName,
                    Status = order.Status.GetArabicValue(),
                    CreatedOn = order.CreatedOn
                });
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<RadiologyOrderResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> UpdateStatusAsync(
        int id,
        RadiologyStatus status,
        CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<RadiologyOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        order.Status = status;

        if (status == RadiologyStatus.CheckedIn)
            order.CheckInTime = DateTime.UtcNow;

        _unitOfWork.Repository<RadiologyOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }

    public async Task<ApiResponse<string>> CancelAsync(
        int id,
        string? reason,
        CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<RadiologyOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        order.Status = RadiologyStatus.Cancelled;
        order.CancellationReason = reason;
        order.EndTime = DateTime.UtcNow;

        _unitOfWork.Repository<RadiologyOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }

    public async Task<ApiResponse<string>> CompleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<RadiologyOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (!order.Results.Any())
            return ApiResponse<string>.Failure(
                AppErrors.TransactionFailed,
                "لا يمكن إنهاء الطلب بدون تقرير");

        if (order.Status == RadiologyStatus.Cancelled)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

        order.Status = RadiologyStatus.Completed;
        order.EndTime = DateTime.UtcNow;

        _unitOfWork.Repository<RadiologyOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }

    public async Task<ApiResponse<PagedResponse<RadiologyOrderResponse>>> GetAllAsync(
        SearchRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new RadiologyOrderSpecification(request);
        var countSpec = new RadiologyOrderSpecification(request);
        countSpec.DisablePagination();

        var orders = await _unitOfWork.Repository<RadiologyOrder>()
            .ListAsync(spec, cancellationToken);

        var totalCount = await _unitOfWork.Repository<RadiologyOrder>()
            .CountBySpecAsync(countSpec, cancellationToken);

        var response = orders.Select(MapToResponse).ToList();

        return ApiResponse<PagedResponse<RadiologyOrderResponse>>.Success(
            AppErrors.Success,
            new PagedResponse<RadiologyOrderResponse>(
                response,
                totalCount,
                request.PageNumber,
                request.PageSize));
    }

    public async Task<ApiResponse<RadiologyOrderDetailsResponse>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var spec = new RadiologyOrderSpecification(id);

        var order = await _unitOfWork.Repository<RadiologyOrder>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (order == null)
            return ApiResponse<RadiologyOrderDetailsResponse>.Failure(AppErrors.NotFound);

        return ApiResponse<RadiologyOrderDetailsResponse>.Success(
            AppErrors.Success,
            MapToDetailsResponse(order));
    }

    private static RadiologyOrderResponse MapToResponse(RadiologyOrder o)
    {
        return new RadiologyOrderResponse
        {
            Id = o.Id,
            RadiologyNumber = o.AppointmentRadiologyNumber,
            PatientName = o.Patient.FullName,
            PatientPhone = o.Patient.Phone,
            Status = o.Status.GetArabicValue(),
            PaymentMethod = o.PaymentMethod,
            BillingStatus = o.BillingStatus,
            CreatedOn = o.CreatedOn
        };
    }

    private static RadiologyOrderDetailsResponse MapToDetailsResponse(RadiologyOrder o)
    {
        return new RadiologyOrderDetailsResponse
        {
            Id = o.Id,
            RadiologyNumber = o.AppointmentRadiologyNumber,

            PatientId = o.PatientId,
            PatientName = o.Patient.FullName,
            PatientPhone = o.Patient.Phone,

            Status = o.Status.GetArabicValue(),
            PaymentMethod = o.PaymentMethod,
            BillingStatus = o.BillingStatus,

            CreatedOn = o.CreatedOn,
            CheckInTime = o.CheckInTime,
            EndTime = o.EndTime,

            Services = o.MedicalServiceDetails.Select(d => new RadiologyOrderServiceDto
            {
                MedicalServiceDetailId = d.Id,
                MedicalServiceId = d.MedicalServiceId,
                ServiceName = d.MedicalService.Name
            }).ToList(),

            Results = o.Results.Select(r => new RadiologyResultDto
            {
                MedicalServiceDetailId = r.MedicalServiceDetailId,
                ServiceName = r.MedicalServiceDetail.MedicalService.Name,
                Report = r.Report,
                ImageUrl = r.ImageUrl,
                PerformedOn = r.PerformedOn
            }).ToList()
        };
    }
}