using mogaHMS.Domain.Contracts.Appointments;
using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Contracts.Radiology;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Labs;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static mogaHMS.Services.Specifications.LabOrderSpecification;
using static mogaHMS.Services.Specifications.RadiologyOrderSpecification;

namespace mogaHMS.Services.Services.LabModule;

public class LabService : ILabOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encounterCodeGenerator;
    private readonly IAppointmentService _appointmentService;
 

    public LabService(IUnitOfWork unitOfWork, IEncounterCodeGenerator encounterCodeGenerator , IAppointmentService appointmentService )
    {
        _unitOfWork = unitOfWork;
        _encounterCodeGenerator = encounterCodeGenerator;
        _appointmentService = appointmentService;
    }

    public async Task<ApiResponse<LabOrderResponse>> CreateAsync(CreateLabOrderRequest request,CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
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

            if (!request.MedicalServiceIds.Any())
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<LabOrderResponse>.Failure(AppErrors.InvalidInput);
            }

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
            var serviceId = request.MedicalServiceIds.First();
            var today = DateTime.UtcNow.Date;

            var labNumber = await _unitOfWork.Repository<LabOrder>()
                .Query(l =>
                    !l.IsDeleted &&
                    l.AppointmentDate.HasValue &&
                    l.AppointmentDate.Value.Date == today &&
                    l.MedicalServiceDetails.Any(d =>
                        d.MedicalServiceId == serviceId
                    )
                )
                .CountAsync(cancellationToken) + 1;

            var openShift = await _appointmentService.GetOrCreateOpenShiftAsync(cancellationToken);
            var labOrder = new LabOrder
            {
                PatientId = patient.Id,
                EncounterId = encounter.Id,
                AppointmentLabNumber = labNumber,
                AppointmentDate = DateTime.UtcNow,
                Status = LabStatus.Pending,
                PaymentMethod = request.PaymentMethod,
                ShiftId = openShift.Id
            };

            await _unitOfWork.Repository<LabOrder>()
                .AddAsync(labOrder, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            var serviceDetails = request.MedicalServiceIds.Select(id =>
                new MedicalServiceDetail
                {
                    MedicalServiceId = id,
                    LabOrderId = labOrder.Id,
                    EncounterId = encounter.Id,
                    ServiceDate = DateTime.UtcNow,
                    LabOrder = labOrder
                }).ToList();

            await _unitOfWork.Repository<MedicalServiceDetail>()
                .AddRangeAsync(serviceDetails, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            #region Reload & Response

            var orderWithServices =
                await _unitOfWork.Repository<LabOrder>()
                    .GetEntityWithSpecAsync(
                        new LabOrderWithServicesSpecification(labOrder.Id),
                        cancellationToken);

            return ApiResponse<LabOrderResponse>
                .Success(AppErrors.AddSuccess, MapToResponse(orderWithServices));

            #endregion
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<LabOrderResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> CheckInAsync(int id, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<LabOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (order.Status != LabStatus.Pending)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

        order.Status = LabStatus.CheckedIn;
        order.CheckInTime = DateTime.UtcNow;

        _unitOfWork.Repository<LabOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }

    public async Task<ApiResponse<string>> AnalyseOrderAsync(int id, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<LabOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);
        if (order.Status != LabStatus.CheckedIn)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);


        order.Status = LabStatus.AnalysisSamples;
        _unitOfWork.Repository<LabOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }

    public async Task<ApiResponse<string>> CancelAsync(  int id,string? reason, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<LabOrder>()
            .GetByIdAsync(id, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        order.Status = LabStatus.Cancelled;
        order.CancellationReason = reason;
        order.EndTime = DateTime.UtcNow;

        _unitOfWork.Repository<LabOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }

    public async Task<ApiResponse<string>> AddOrUpdateResultAsync(AddLabResultRequest request,CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<LabOrder>().GetEntityWithSpecAsync( new LabOrderSpecification(request.LabOrderId), cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (order.Status == LabStatus.Cancelled)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

        if (!request.PerformedById.HasValue)
            return ApiResponse<string>.Failure( AppErrors.InvalidInput, "يجب تحديد القائم بإجراء التحليل");

        var detail = order.MedicalServiceDetails.FirstOrDefault(d => d.Id == request.MedicalServiceDetailId);

        if (detail == null)
            return ApiResponse<string>.Failure( AppErrors.InvalidInput, "الخدمة غير موجودة ضمن الطلب");

        var result = order.Results.FirstOrDefault(r => r.MedicalServiceDetailId == request.MedicalServiceDetailId);

        if (result == null)
        {
            result = new LabResult
            {
                LabOrderId = order.Id,
                MedicalServiceDetailId = request.MedicalServiceDetailId,
                PerformedById = request.PerformedById.Value
            };

            await _unitOfWork.Repository<LabResult>().AddAsync(result, cancellationToken);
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
                "lab-results",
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

                result.Attachments.Add(new LabResultAttachment
                {
                    FilePath = $"/uploads/lab-results/{order.Id}/{result.Id}/{fileName}",
                    FileName = file.FileName,
                    ContentType = file.ContentType
                });
            }
        }

        order.Status = LabStatus.Completed;
        order.EndTime = DateTime.UtcNow;
        order.AssignedTechnicianId = request.PerformedById;

        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success, "تم حفظ نتيجة التحليل بنجاح");
    }

    public async Task<ApiResponse<string>> CompleteAsync(int labOrderId,CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<LabOrder>()
            .GetEntityWithSpecAsync(
                new LabOrderSpecification(labOrderId),
                cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        if (order.Status == LabStatus.Cancelled)
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

        var requiredCount = order.MedicalServiceDetails.Count;
        var resultCount = order.Results
            .Select(r => r.MedicalServiceDetailId)
            .Distinct()
            .Count();

        if (requiredCount == 0 || resultCount < requiredCount)
            return ApiResponse<string>.Failure(
                AppErrors.TransactionFailed,
                "لم يتم إدخال نتائج جميع التحاليل");

        order.Status = LabStatus.Completed;
        order.EndTime = DateTime.UtcNow;

        _unitOfWork.Repository<LabOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
    }


    public async Task<ApiResponse<PagedResponse<LabOrderResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        var spec = new LabOrderSpecification(request);
        var countSpec = new LabOrderSpecification(request);
        countSpec.DisablePagination();

        var appointments = await _unitOfWork.Repository<LabOrder>().ListAsync(spec, cancellationToken);

        var totalCount = await _unitOfWork.Repository<LabOrder>().CountBySpecAsync(countSpec, cancellationToken);

        var response = appointments.Select(MapToResponse).ToList();

        return ApiResponse<PagedResponse<LabOrderResponse>>.Success(AppErrors.Success, new PagedResponse<LabOrderResponse>(response, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<ApiResponse<LabOrderDetailsResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var spec = new LabOrderSpecification(id);
        var appointment = await _unitOfWork.Repository<LabOrder>().GetEntityWithSpecAsync(spec, cancellationToken);

        if (appointment == null)
            return ApiResponse<LabOrderDetailsResponse>.Failure(AppErrors.NotFound);

        return ApiResponse<LabOrderDetailsResponse>.Success(AppErrors.Success, MapToDetailsResponse(appointment));
    }


    private static LabOrderResponse MapToResponse(LabOrder o)
    {
        var firstService = o.MedicalServiceDetails
            .Select(d => d.MedicalService)
            .FirstOrDefault();

        return new LabOrderResponse
        {
            Id = o.Id,
            LabNumber = o.AppointmentLabNumber,

            PatientName = o.Patient.FullName,
            PatientPhone = o.Patient.Phone,

            Status = o.Status.GetArabicValue(),
            PaymentMethod = o.PaymentMethod,

            MedicalServiceName = firstService?.Name ?? string.Empty,
            MedicalServicePrice = firstService?.Price ?? 0,

            CreatedOn = o.CreatedOn
        };
    }

    private static LabOrderDetailsResponse MapToDetailsResponse(LabOrder o)
    {
        return new LabOrderDetailsResponse
        {
            Id = o.Id,
            LabNumber = o.AppointmentLabNumber,

            PatientId = o.PatientId,
            PatientName = o.Patient.FullName,
            PatientPhone = o.Patient.Phone,

            Status = o.Status.GetArabicValue(),
            RawStatus = o.Status,

            PaymentMethod = o.PaymentMethod,
            BillingStatus = o.BillingStatus,

            CreatedOn = o.CreatedOn,
            CheckInTime = o.CheckInTime,
            EndTime = o.EndTime,

            Services = o.MedicalServiceDetails.Select(d => new LabOrderServiceDto
            {
                MedicalServiceDetailId = d.Id,
                MedicalServiceId = d.MedicalServiceId,
                ServiceName = d.MedicalService.Name
            }).ToList(),

            Results = o.Results.Select(r => new LabResultDto
            {
                MedicalServiceDetailId = r.MedicalServiceDetailId,
                ServiceName = r.MedicalServiceDetail.MedicalService.Name,

                IsAbnormal = r.IsAbnormal,
                ResultDate = r.ResultDate,

                Attachments = r.Attachments.Select(a => new LabResultAttachmentDto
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