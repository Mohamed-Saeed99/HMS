using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Contracts.Radiology;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Radiology;
using mogaHMS.Services.Specifications;
using static mogaHMS.Services.Specifications.RadiologyOrderSpecification;

namespace mogaHMS.Services.Services.RaiologyModule;

public class RadiologyService : IRadiologyOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encounterCodeGenerator;
    private readonly IAppointmentService _appointmentService;


    public RadiologyService(IUnitOfWork unitOfWork,IEncounterCodeGenerator encounterCodeGenerator , IAppointmentService appointmentService)
    {
        _unitOfWork = unitOfWork;
        _encounterCodeGenerator = encounterCodeGenerator;
        _appointmentService = appointmentService;
    }

    public async Task<ApiResponse<RadiologyOrderResponse>> CreateAsync(CreateRadiologyOrderRequest request, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            #region Patient

            var patientRepo = _unitOfWork.Repository<Patient>();

            var patient = await patientRepo
                .Query(p => p.Phone == request.PatientPhone)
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

            #endregion

            #region Validation

            if (request.MedicalServiceIds == null || !request.MedicalServiceIds.Any())
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<RadiologyOrderResponse>.Failure(AppErrors.InvalidInput);
            }

            #endregion

            #region Encounter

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

            #endregion

            #region Radiology Order
            var serviceId = request.MedicalServiceIds.First();
            var today = DateTime.UtcNow.Date;

            var radiologyNumber = await _unitOfWork.Repository<RadiologyOrder>()
                .Query(o =>
                    !o.IsDeleted &&
                    o.AppointmentDate.HasValue &&
                    o.AppointmentDate.Value.Date == today &&
                    o.MedicalServiceDetails.Any(d =>
                        d.MedicalServiceId == serviceId
                    )
                )
                .CountAsync(cancellationToken) + 1;

            var openShift = await _appointmentService
                .GetOrCreateOpenShiftAsync(cancellationToken);

            var order = new RadiologyOrder
            {
                PatientId = patient.Id,
                EncounterId = encounter.Id,
                AppointmentDate = DateTime.UtcNow,
                AppointmentRadiologyNumber = radiologyNumber,
                Status = RadiologyStatus.Pending,
                PaymentMethod = request.PaymentMethod,
                ShiftId = openShift.Id
            };

            await _unitOfWork.Repository<RadiologyOrder>()
                .AddAsync(order, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            #endregion

            #region Services

            var details = request.MedicalServiceIds.Select(id =>
                new MedicalServiceDetail
                {
                    RadiologyOrderId = order.Id,
                    MedicalServiceId = id,
                    EncounterId = encounter.Id,
                    ServiceDate = DateTime.UtcNow
                }).ToList();

            await _unitOfWork.Repository<MedicalServiceDetail>()
                .AddRangeAsync(details, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            #endregion

            #region Reload & Response

            var orderWithServices =
                await _unitOfWork.Repository<RadiologyOrder>()
                    .GetEntityWithSpecAsync(
                        new RadiologyOrderWithServicesSpecification(order.Id),
                        cancellationToken);

            return ApiResponse<RadiologyOrderResponse>
                .Success(AppErrors.AddSuccess, MapToResponse(orderWithServices));

            #endregion
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<RadiologyOrderResponse>
                .Failure(AppErrors.TransactionFailed);
        }
    }


    public async Task<ApiResponse<string>> CheckInAsync(int id, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<RadiologyOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (order.Status != RadiologyStatus.Pending)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

        order.Status = RadiologyStatus.CheckedIn;
        order.CheckInTime = DateTime.UtcNow;

        _unitOfWork.Repository<RadiologyOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }
    
    public async Task<ApiResponse<string>> AnalyseOrderAsync(int id, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<RadiologyOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);
        if (order.Status != RadiologyStatus.CheckedIn)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);


        order.Status = RadiologyStatus.InProgress;
        _unitOfWork.Repository<RadiologyOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }

    public async Task<ApiResponse<string>> CancelAsync(int id,string? reason,CancellationToken cancellationToken)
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

    public async Task<ApiResponse<string>> CompleteAsync(int id,CancellationToken cancellationToken)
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

    public async Task<ApiResponse<string>> AddOrUpdateResultAsync(AddRadiologyResultRequest request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<RadiologyOrder>().GetEntityWithSpecAsync(new RadiologyOrderSpecification(request.RadiologyOrderId), cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (order.Status == RadiologyStatus.Cancelled)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

        if (!request.PerformedById.HasValue)
            return ApiResponse<string>.Failure(AppErrors.InvalidInput, "يجب تحديد القائم بإجراء الأشعة");

        var detail = order.MedicalServiceDetails.FirstOrDefault(d => d.Id == request.MedicalServiceDetailId);

        if (detail == null)
            return ApiResponse<string>.Failure(AppErrors.InvalidInput, "الخدمة غير موجودة ضمن الطلب");

        var result = order.Results.FirstOrDefault(r => r.MedicalServiceDetailId == request.MedicalServiceDetailId);

        if (result == null)
        {
            result = new RadiologyResult
            {
                RadiologyOrderId = order.Id,
                MedicalServiceDetailId = request.MedicalServiceDetailId,
                PerformedById = request.PerformedById.Value
            };

            await _unitOfWork.Repository<RadiologyResult>().AddAsync(result, cancellationToken);
        }

        result.IsAbnormal = request.IsAbnormal;
        result.Diagnosis = request.Diagnosis;
        result.Recommendations = request.Recommendations;
        result.ResultDate = DateTime.UtcNow;
        result.PerformedById = request.PerformedById.Value;

        if (request.Files != null && request.Files.Any())
        {
            var uploadsRoot = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "radiology-results",
                order.Id.ToString(),
                result.Id.ToString());

            if (!Directory.Exists(uploadsRoot))
                Directory.CreateDirectory(uploadsRoot);

            foreach (var file in request.Files)
            {
                if (file.Length == 0)
                    continue;

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsRoot, fileName);

                await using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream, cancellationToken);

                result.Attachments.Add(new RadiologyResultAttachment
                {
                    FilePath = $"/uploads/radiology-results/{order.Id}/{result.Id}/{fileName}",
                    FileName = file.FileName,
                    ContentType = file.ContentType
                });
            }
        }

        order.Status = RadiologyStatus.Completed;
        order.EndTime = DateTime.UtcNow;
        order.AssignedTechnicianId = request.PerformedById;

        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success, "تم حفظ نتيجة التحليل بنجاح");
    }

    public async Task<ApiResponse<PagedResponse<RadiologyOrderResponse>>> GetAllAsync(SearchRequest request,CancellationToken cancellationToken)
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

    public async Task<ApiResponse<RadiologyOrderDetailsResponse>> GetByIdAsync( int id,CancellationToken cancellationToken)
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
        var firstService = o.MedicalServiceDetails
            .Select(d => d.MedicalService)
            .FirstOrDefault();

        return new RadiologyOrderResponse
        {
            Id = o.Id,
            RadiologyNumber = o.AppointmentRadiologyNumber,

            PatientName = o.Patient.FullName,
            PatientPhone = o.Patient.Phone,

            Status = o.Status.GetArabicValue(),
            PaymentMethod = o.PaymentMethod,

            MedicalServiceName = firstService?.Name ?? string.Empty,
            MedicalServicePrice = firstService?.Price ?? 0,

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

                IsAbnormal = r.IsAbnormal,
                ResultDate = r.ResultDate,

                Attachments = r.Attachments.Select(a => new RadiologyResultAttachmentDto
                {
                    Id = a.Id,
                    FileName = a.FileName,
                    FilePath = a.FilePath,
                    ContentType = a.ContentType
                }).ToList()
            }).ToList()
        };
    }
}