using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using mogaHMS.Domain.Contracts.Appointments;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
using static mogaHMS.Services.Specifications.AppointmentSpecification;

namespace mogaHMS.Services.Services.AppointmentModule
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncounterCodeGenerator _encounterCodeGenerator;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDailyRestrictionService _dailyRestrictionService;
        private readonly ISettingsService _settingsService;
        public AppointmentService(
            IUnitOfWork unitOfWork,
            IEncounterCodeGenerator encounterCodeGenerator,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IDailyRestrictionService dailyRestrictionService,
            ISettingsService settingsService
            )
        {
            _unitOfWork = unitOfWork;
            _encounterCodeGenerator = encounterCodeGenerator;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _dailyRestrictionService = dailyRestrictionService;
            _settingsService = settingsService;
        }
        public async Task<ApiResponse<PagedResponse<AppointmentResponse>>> GetAllAsync( SearchRequest request, CancellationToken cancellationToken = default)
        {
            var spec = new AppointmentSpecification(request);
            var countSpec = new AppointmentSpecification(request);
            countSpec.DisablePagination();

            var appointments = await _unitOfWork.Repository<Appointment>().ListAsync(spec, cancellationToken);

            var totalCount = await _unitOfWork.Repository<Appointment>().CountBySpecAsync(countSpec, cancellationToken);

            var response = appointments.Select(MapToResponse).ToList();

            return ApiResponse<PagedResponse<AppointmentResponse>>.Success(AppErrors.Success, new PagedResponse<AppointmentResponse>(response, totalCount, request.PageNumber, request.PageSize));
        }

        public async Task<ApiResponse<AppointmentResponse>> GetByIdAsync(int id,CancellationToken cancellationToken = default)
        {
            var spec = new AppointmentSpecification(id);
            var appointment = await _unitOfWork.Repository<Appointment>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (appointment == null)
                return ApiResponse<AppointmentResponse>.Failure(AppErrors.NotFound);

            return ApiResponse<AppointmentResponse>.Success(AppErrors.Success, MapToResponse(appointment));
        }

        public async Task<ApiResponse<AppointmentResponse>> CreateAsync(
            CreateAppointmentRequest request,
            CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // ================== 1) Patient ==================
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
                        Status = PatientStatus.Active,
                        LastVisitDate = DateTime.UtcNow
                    };

                    await patientRepo.AddAsync(patient, cancellationToken);
                }
                else
                {
                    patient.FullName = request.PatientName;
                    patient.Gender = request.Gender;
                    patient.LastVisitDate = DateTime.UtcNow;

                    patientRepo.Update(patient);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                // ================== 2) Insurance (PatientInsurance) ==================
                InsurancePlan? plan = null;
                InsuranceCategory? category = null;

                if (request.IsInsurance)
                {
                    if (!request.InsuranceCompanyId.HasValue ||
                        !request.InsurancePlanId.HasValue ||
                        string.IsNullOrWhiteSpace(request.InsuranceNumber))
                    {
                        return ApiResponse<AppointmentResponse>.Failure(
                            new ErrorModel("بيانات التأمين غير مكتملة", AppErrors.InvalidInput.Status));
                    }

                    var existingInsurance = await _unitOfWork.Repository<PatientInsurance>()
                        .Query(x => x.PatientId == patient.Id && x.IsActive)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (existingInsurance == null ||
                        existingInsurance.InsurancePlanId != request.InsurancePlanId)
                    {
                        if (existingInsurance != null)
                        {
                            existingInsurance.IsActive = false;
                            _unitOfWork.Repository<PatientInsurance>().Update(existingInsurance);
                        }

                        await _unitOfWork.Repository<PatientInsurance>().AddAsync(
                            new PatientInsurance
                            {
                                PatientId = patient.Id,
                                InsuranceCompanyId = request.InsuranceCompanyId.Value,
                                InsurancePlanId = request.InsurancePlanId.Value,
                                InsuranceCategoryId = request.InsuranceCategoryId,
                                PolicyNumber = request.InsuranceNumber,
                                IsPrimary = true,
                                IsActive = true
                            },
                            cancellationToken);
                    }

                    plan = await _unitOfWork.Repository<InsurancePlan>()
                        .GetByIdAsync(request.InsurancePlanId.Value, cancellationToken)
                        ?? throw new Exception("خطة التأمين غير موجودة");

                    if (request.InsuranceCategoryId.HasValue)
                    {
                        category = await _unitOfWork.Repository<InsuranceCategory>()
                            .GetByIdAsync(request.InsuranceCategoryId.Value, cancellationToken);
                    }
                }

                // ================== 3) Validate Services ==================
                if (request.MedicalServiceIds == null || !request.MedicalServiceIds.Any())
                    return ApiResponse<AppointmentResponse>.Failure(AppErrors.InvalidInput);

                if (request.AppointmentDate == default)
                    return ApiResponse<AppointmentResponse>.Failure(AppErrors.InvalidInput);

                // ================== 4) Encounter ==================
                var encounterCode = await _encounterCodeGenerator
                    .GenerateAsync(EncounterType.Outpatient, cancellationToken);

                var encounter = new Encounter
                {
                    PatientId = patient.Id,
                    DoctorId = request.DoctorId,
                    Type = EncounterType.Outpatient,
                    EncounterCode = encounterCode
                };

                await _unitOfWork.Repository<Encounter>()
                    .AddAsync(encounter, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                // ================== 5) Appointment ==================
                var appointmentDateOnly = request.AppointmentDate.Date;

                var appointmentNumber = await _unitOfWork.Repository<Appointment>()
                    .Query(a =>
                        !a.IsDeleted &&
                        a.AppointmentDate.HasValue &&
                        a.AppointmentDate.Value.Date == appointmentDateOnly &&
                        a.DoctorId == request.DoctorId)
                    .CountAsync(cancellationToken) + 1;

                var openShift = await GetOrCreateOpenShiftAsync(cancellationToken);

                var appointment = new Appointment
                {
                    PatientId = patient.Id,
                    DoctorId = request.DoctorId,
                    AppointmentDate = request.AppointmentDate,
                    Type = request.AppointmentType,
                    Status = AppointmentStatus.Pending,
                    EncounterId = encounter.Id,
                    AppointmentNumber = appointmentNumber,
                    ShiftId = openShift.Id,
                    IsInsurance = request.IsInsurance,
                    PaymentMethod = request.IsInsurance
                        ? PaymentMethodType.Insurance
                        : request.PaymentMethod
                };

                await _unitOfWork.Repository<Appointment>()
                    .AddAsync(appointment, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                // ================== 6) Medical Service Details ==================
                var services = await _unitOfWork.Repository<MedicalService>()
                    .Query(x => request.MedicalServiceIds.Contains(x.Id))
                    .ToListAsync(cancellationToken);

                var serviceDetails = services.Select(service =>
                {
                    var price = service.Price ?? 0m;

                    var insurancePercent = request.IsInsurance
                        ? category?.CoveragePercentage ?? plan!.DefaultCoveragePercentage
                        : 0;

                    var insuranceAmount = price * insurancePercent / 100;
                    var patientAmount = price - insuranceAmount;

                    return new MedicalServiceDetail
                    {
                        AppointmentId = appointment.Id,
                        MedicalServiceId = service.Id,
                        ServiceDate = DateTime.UtcNow,

                        InsuranceCompanyId = request.IsInsurance ? request.InsuranceCompanyId : null,
                        InsurancePlanId = request.IsInsurance ? request.InsurancePlanId : null,
                        InsuranceCategoryId = request.IsInsurance ? request.InsuranceCategoryId : null,

                        TotalPrice = price,
                        InsuranceAmount = insuranceAmount,
                        PatientAmount = patientAmount
                    };
                }).ToList();

                await _unitOfWork.Repository<MedicalServiceDetail>()
                    .AddRangeAsync(serviceDetails, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
                if (request.IsInsurance)
                {
                    var totalInsuranceAmount = serviceDetails.Sum(x => x.InsuranceAmount);

                    if (totalInsuranceAmount > 0)
                    {
                        var insuranceCompany = await _unitOfWork.Repository<InsuranceCompany>()
                            .GetByIdAsync(request.InsuranceCompanyId!.Value, cancellationToken)
                            ?? throw new Exception("شركة التأمين غير موجودة");

                        var restrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken);
                        var settingsResult = await _settingsService.GetAsync(cancellationToken);

                        var shiftRevenueAccountId = settingsResult.Result?.ShiftRevenueAccountId;

                        if (shiftRevenueAccountId == null)
                        {
                            throw new Exception("حساب إيراد الشيفت غير معرف في الإعدادات");
                        }

                        var dailyRestriction = new DailyRestriction
                        {
                            RestrictionNumber = restrictionNumber,
                            DocumentNumber = appointment.AppointmentNumber.ToString(),
                            RestrictionType = RestrictionTypes.DoubleEntry,
                            AccountingGuidance = AccountingGuidances.Accrual,
                            RestrictionDate = DateTime.UtcNow,
                            Description =$"استحقاق شركة التأمين {insuranceCompany.Name} عن حجز رقم {appointment.AppointmentNumber}",
                            Details = new List<DailyRestrictionDetail>
                            {
                                new DailyRestrictionDetail
                                {
                                    AccountId = insuranceCompany.AccountTreeId,
                                    Debit = totalInsuranceAmount,
                                    Credit = 0,
                                    Note = $"مدين: تحميل شركة التأمين بقيمة {totalInsuranceAmount:N2}",
                                },
                                new DailyRestrictionDetail
                                {
                                    AccountId = shiftRevenueAccountId, 
                                    Debit = 0,
                                    Credit = totalInsuranceAmount,
                                    Note = $"دائن: إثبات إيراد خدمات طبية على شركة التأمين"
                                }
                            }
                        };

                        await _unitOfWork.Repository<DailyRestriction>()
                            .AddAsync(dailyRestriction, cancellationToken);

                        await _unitOfWork.CompleteAsync(cancellationToken);
                    }
                }

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var appointmentWithServices =
                    await _unitOfWork.Repository<Appointment>()
                        .GetEntityWithSpecAsync(
                            new AppointmentWithServicesSpecification(appointment.Id),
                            cancellationToken);

                return ApiResponse<AppointmentResponse>
                    .Success(AppErrors.AddSuccess, MapToResponse(appointmentWithServices));
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<AppointmentResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<AppointmentResponse>> UpdateAsync(int appointmentId, UpdateAppointmentRequest request,CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var appointmentRepo = _unitOfWork.Repository<Appointment>();

                var appointment = await appointmentRepo
                    .GetEntityWithSpecAsync(
                        new AppointmentWithServicesSpecification(appointmentId),
                        cancellationToken);

                if (appointment == null)
                    return ApiResponse<AppointmentResponse>.Failure(AppErrors.NotFound);

                var patient = appointment.Patient;

                patient.FullName = request.PatientName;
                patient.Phone = request.PatientPhone;
                patient.Gender = request.Gender;
                patient.InsuranceCompanyId = request.InsuranceCompanyId;
                patient.InsuranceCategoryId = request.InsuranceCategoryId;
                patient.InsuranceNumber = request.InsuranceNumber;
                patient.LastVisitDate = DateTime.UtcNow;

                _unitOfWork.Repository<Patient>().Update(patient);

                var dateChanged =
                    appointment.AppointmentDate?.Date != request.AppointmentDate.Date;

                var doctorChanged =
                    appointment.DoctorId != request.DoctorId;

                if (dateChanged || doctorChanged)
                {
                    var newDate = request.AppointmentDate.Date;

                    appointment.AppointmentNumber =
                        await _unitOfWork.Repository<Appointment>()
                            .Query(a =>
                                !a.IsDeleted &&
                                a.Id != appointment.Id &&
                                a.DoctorId == request.DoctorId &&
                                a.AppointmentDate.HasValue &&
                                a.AppointmentDate.Value.Date == newDate)
                            .CountAsync(cancellationToken) + 1;
                }

                appointment.AppointmentDate = request.AppointmentDate;
                appointment.DoctorId = request.DoctorId;
                appointment.Type = request.AppointmentType;
                appointment.PaymentMethod = request.PaymentMethod;

                appointmentRepo.Update(appointment);

                await _unitOfWork.CompleteAsync(cancellationToken);

                var serviceRepo = _unitOfWork.Repository<MedicalServiceDetail>();

                var oldServices = appointment.MedicalServiceDetails.ToList();
                serviceRepo.RemoveRange(oldServices);

                var newServices = request.MedicalServiceIds.Select(serviceId =>
                    new MedicalServiceDetail
                    {
                        AppointmentId = appointment.Id,
                        MedicalServiceId = serviceId,
                        ServiceDate = DateTime.UtcNow
                    }).ToList();

                await serviceRepo.AddRangeAsync(newServices, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var updatedAppointment =
                    await appointmentRepo.GetEntityWithSpecAsync(
                        new AppointmentWithServicesSpecification(appointment.Id),
                        cancellationToken);

                return ApiResponse<AppointmentResponse>
                    .Success(AppErrors.UpdateSuccess, MapToResponse(updatedAppointment));
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<AppointmentResponse>
                    .Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<string>> CheckInAsync(int appointmentId,CancellationToken cancellationToken = default)
        {
            var appointment = await _unitOfWork.Repository<Appointment>().GetByIdAsync(appointmentId, cancellationToken);

            if (appointment == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            appointment.CheckInTime = DateTime.UtcNow;
            appointment.Status = AppointmentStatus.CheckedIn;

            _unitOfWork.Repository<Appointment>().Update(appointment);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
        }

        public async Task<ApiResponse<string>> CompleteAsync(int appointmentId, CancellationToken cancellationToken = default)
        {
            var appointment = await _unitOfWork.Repository<Appointment>().GetByIdAsync(appointmentId, cancellationToken);

            if (appointment == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            appointment.EndTime = DateTime.UtcNow;
            appointment.Status = AppointmentStatus.Completed;
            appointment.IsClosed = true;

            _unitOfWork.Repository<Appointment>().Update(appointment);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
        }

        public async Task<ApiResponse<string>> CancelAsync( int appointmentId,string? reason,CancellationToken cancellationToken = default)
        {
            var appointment = await _unitOfWork.Repository<Appointment>().GetByIdAsync(appointmentId, cancellationToken);

            if (appointment == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            appointment.Status = AppointmentStatus.Cancelled;
            appointment.CancellationReason = reason;

            _unitOfWork.Repository<Appointment>().Update(appointment);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
        }

        public async Task<ApiResponse<AppointmentSummaryResponse>> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var appointments = await _unitOfWork.Repository<Appointment>()
                    .Query(a => !a.IsDeleted)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var response = new AppointmentSummaryResponse
                {
                    TotalGeneral = appointments.Count(a => a.Type == AppointmentType.General),
                    TotalConsultation = appointments.Count(a => a.Type == AppointmentType.Consultation),
                    TotalFollowUp = appointments.Count(a => a.Type == AppointmentType.FollowUp),
                    Pending = appointments.Count(a => a.Status == AppointmentStatus.Pending),
                    CheckedIn = appointments.Count(a => a.Status == AppointmentStatus.CheckedIn),
                    Completed = appointments.Count(a => a.Status == AppointmentStatus.Completed),
                    Cancelled = appointments.Count(a => a.Status == AppointmentStatus.Cancelled)
                };

                return ApiResponse<AppointmentSummaryResponse>
                    .Success(AppErrors.Success, response);
            }
            catch
            {
                return ApiResponse<AppointmentSummaryResponse>.Failure(AppErrors.TransactionFailed);
            }
        }
        public async Task<ApiResponse<ClosedShiftResponse>> CloseShiftAsync(CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var openShift = await _unitOfWork.Repository<Shift>()
                    .Query(s => s.IsOpen)
                    .FirstOrDefaultAsync(cancellationToken);

                if (openShift == null)
                    return ApiResponse<ClosedShiftResponse>
                        .Failure(AppErrors.NoOpenShift);

                // ================== 1) Appointments ==================
                var appointments = await _unitOfWork.Repository<Appointment>()
                    .Query(a =>
                        a.ShiftId == openShift.Id &&
                        a.Status != AppointmentStatus.Cancelled)
                    .Include(a => a.MedicalServiceDetails)
                        .ThenInclude(d => d.MedicalService)
                    .ToListAsync(cancellationToken);

                // ================== 2) Emergency Visits ==================
                var emergencyVisits = await _unitOfWork.Repository<EmergencyVisit>()
                    .Query(e =>
                        e.ShiftId == openShift.Id &&
                        !e.IsFinancialClosed)
                    .Include(e => e.MedicalService)
                    .ToListAsync(cancellationToken);

                // ================== 3) Lab Orders + Results ==================
                var labOrders = await _unitOfWork.Repository<LabOrder>()
                    .Query(l =>
                        l.ShiftId == openShift.Id &&
                        !l.IsFinancialClosed &&
                        l.Status != LabStatus.Cancelled)
                    .Include(l => l.Results)
                        .ThenInclude(r => r.MedicalServiceDetail)
                            .ThenInclude(d => d.MedicalService)
                    .ToListAsync(cancellationToken);

                // ================== 4) Radiology Orders + Results ==================
                var radiologyOrders = await _unitOfWork.Repository<RadiologyOrder>()
                    .Query(r =>
                        r.ShiftId == openShift.Id &&
                        !r.IsFinancialClosed &&
                        r.Status != RadiologyStatus.Cancelled)
                    .Include(r => r.Results)
                        .ThenInclude(res => res.MedicalServiceDetail)
                            .ThenInclude(d => d.MedicalService)
                    .ToListAsync(cancellationToken);

                // ================== 5) Appointment Services ==================
                var appointmentServices = appointments
                    .SelectMany(a => a.MedicalServiceDetails.Select(d => new
                    {
                        a.DoctorId,
                        d.MedicalServiceId,
                        d.MedicalService!.Name,
                        CashPrice = d.PatientAmount
                    }))
                    .GroupBy(x => new
                    {
                        x.DoctorId,
                        x.MedicalServiceId,
                        x.Name,
                        x.CashPrice
                    })
                    .Select(g => new ShiftMedicalService
                    {
                        ShiftId = openShift.Id,
                        DoctorId = g.Key.DoctorId,
                        MedicalServiceId = g.Key.MedicalServiceId,
                        MedicalServiceName = g.Key.Name,
                        Count = g.Count(),
                        Price = g.Key.CashPrice,
                        TotalPrice = g.Count() * g.Key.CashPrice
                    })
                    .ToList();

                // ================== 7) Emergency Services ==================
                var emergencyServices = emergencyVisits
                    .Where(e =>
                        e.MedicalService != null &&
                        e.MedicalServiceId != null)
                    .GroupBy(e => new
                    {
                        e.DoctorId,
                        e.MedicalServiceId,
                        Name = e.MedicalService!.Name,
                        Price = e.MedicalService!.Price
                    })
                    .Select(g => new ShiftMedicalService
                    {
                        ShiftId = openShift.Id,
                        DoctorId = g.Key.DoctorId,
                        MedicalServiceId = g.Key.MedicalServiceId,
                        MedicalServiceName = g.Key.Name,
                        Count = g.Count(),
                        Price = g.Key.Price,
                        TotalPrice = g.Count() * (g.Key.Price ?? 0)
                    })
                    .ToList();


                // ================== 8) Lab Result Services ==================
                var labServices = labOrders
                    .SelectMany(o => o.Results.Select(r => new
                    {
                        r.PerformedById,
                        r.MedicalServiceDetail.MedicalServiceId,
                        r.MedicalServiceDetail.MedicalService.Name,
                        r.MedicalServiceDetail.MedicalService.Price
                    }))
                    .Where(x => x.PerformedById.HasValue)
                    .GroupBy(x => new
                    {
                        x.PerformedById,
                        x.MedicalServiceId,
                        x.Name,
                        x.Price
                    })
                    .Select(g => new ShiftMedicalService
                    {
                        ShiftId = openShift.Id,
                        DoctorId = g.Key.PerformedById,
                        MedicalServiceId = g.Key.MedicalServiceId,
                        MedicalServiceName = g.Key.Name,
                        Count = g.Count(),
                        Price = g.Key.Price,
                        TotalPrice = g.Count() * (g.Key.Price ?? 0)
                    })
                    .ToList();


                // ================== 9) Radiology Result Services ==================
                var radiologyServices = radiologyOrders
                    .SelectMany(o => o.Results.Select(r => new
                    {
                        r.PerformedById,
                        r.MedicalServiceDetail.MedicalServiceId,
                        r.MedicalServiceDetail.MedicalService.Name,
                        r.MedicalServiceDetail.MedicalService.Price
                    }))
                    .GroupBy(x => new
                    {
                        x.PerformedById,
                        x.MedicalServiceId,
                        x.Name,
                        x.Price
                    })
                    .Select(g => new ShiftMedicalService
                    {
                        ShiftId = openShift.Id,
                        DoctorId = g.Key.PerformedById,
                        MedicalServiceId = g.Key.MedicalServiceId,
                        MedicalServiceName = g.Key.Name,
                        Count = g.Count(),
                        Price = g.Key.Price,
                        TotalPrice = g.Count() * (g.Key.Price ?? 0)
                    })
                    .ToList();


                var allShiftServices = appointmentServices
                    .Concat(emergencyServices)
                    .Concat(labServices)
                    .Concat(radiologyServices)
                    .ToList();

                var totalAmount = allShiftServices.Sum(x => x.TotalPrice);

                var user = _httpContextAccessor.HttpContext?.User;
                var appUser = await _userManager.GetUserAsync(user);
                var closedBy = appUser?.UserName ?? "غير معرف";

                openShift.IsOpen = false;
                openShift.ClosedAt = DateTime.UtcNow;
                openShift.ClosedBy = closedBy;
                openShift.TotalAmount = totalAmount;

                _unitOfWork.Repository<Shift>().Update(openShift);

                await _unitOfWork.Repository<ShiftMedicalService>()
                    .AddRangeAsync(allShiftServices, cancellationToken);

                foreach (var appointment in appointments)
                    appointment.IsClosed = true;

                foreach (var visit in emergencyVisits)
                    visit.IsFinancialClosed = true;

                foreach (var lab in labOrders)
                    lab.IsFinancialClosed = true;

                foreach (var rad in radiologyOrders)
                    rad.IsFinancialClosed = true;

                await _unitOfWork.Repository<Shift>().AddAsync(
                    new Shift
                    {
                        OpenedAt = DateTime.UtcNow,
                        IsOpen = true,
                        TotalAmount = 0
                    },
                    cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<ClosedShiftResponse>.Success(
                    AppErrors.Success,
                    new ClosedShiftResponse
                    {
                        ClosedAt = openShift.ClosedAt,
                        ClosedBy = openShift.ClosedBy,
                        TotalAmount = totalAmount,
                        MedicalServices = allShiftServices.Select(ms =>
                            new MedicalServiceCountResponse
                            {
                                MedicalServiceId = ms.MedicalServiceId,
                                MedicalServiceName = ms.MedicalServiceName,
                                Count = ms.Count,
                                Price = ms.Price,
                                TotalPrice = ms.TotalPrice
                            }).ToList()
                    });
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<ClosedShiftResponse>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<IReadOnlyList<ShiftResponse>>> GetAllShiftsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var shifts = await _unitOfWork.Repository<Shift>()
                    .Query()
                    .Include(s => s.MedicalServices)
                    .OrderByDescending(s => s.OpenedAt)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var result = shifts.Select(s => new ShiftResponse
                {
                    Id = s.Id,
                    OpenedAt = s.OpenedAt,
                    ClosedAt = s.ClosedAt,
                    ClosedBy = s.ClosedBy,
                    TotalAmount = s.TotalAmount,
                    MedicalServices = s.MedicalServices.Select(ms => new ShiftMedicalServiceResponse
                    {
                        MedicalServiceId = ms.MedicalServiceId,
                        MedicalServiceName = ms.MedicalServiceName,
                        Count = ms.Count,
                        Price = ms.Price,
                        TotalPrice = ms.TotalPrice
                    }).ToList()
                }).ToList();

                return ApiResponse<IReadOnlyList<ShiftResponse>>
                    .Success(AppErrors.Success, result);
            }
            catch
            {
                return ApiResponse<IReadOnlyList<ShiftResponse>>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<ShiftResponse>> GetShiftByIdAsync( int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var shift = await _unitOfWork.Repository<Shift>()
                    .Query(s => s.Id == id)
                    .Include(s => s.MedicalServices)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                if (shift == null)
                    return ApiResponse<ShiftResponse>.Failure(AppErrors.NotFound);

                if (!shift.IsOpen)
                {
                    return ApiResponse<ShiftResponse>.Success(
                        AppErrors.Success,
                        new ShiftResponse
                        {
                            Id = shift.Id,
                            OpenedAt = shift.OpenedAt,
                            ClosedAt = shift.ClosedAt,
                            ClosedBy = shift.ClosedBy,
                            TotalAmount = shift.TotalAmount,
                            MedicalServices = shift.MedicalServices.Select(ms =>
                                new ShiftMedicalServiceResponse
                                {
                                    DoctorId = ms.DoctorId,
                                    DoctorName = ms.Doctor?.FullName,
                                    MedicalServiceId = ms.MedicalServiceId,
                                    MedicalServiceName = ms.MedicalServiceName,
                                    Count = ms.Count,
                                    Price = ms.Price,
                                    TotalPrice = ms.TotalPrice
                                }).ToList()
                        });
                }

                // ================== Appointments ==================
                var appointments = await _unitOfWork.Repository<Appointment>()
                    .Query(a =>
                        a.ShiftId == shift.Id &&
                        a.Status != AppointmentStatus.Cancelled)
                    .Include(a => a.MedicalServiceDetails)
                        .ThenInclude(d => d.MedicalService)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var appointmentServices = appointments
                    .SelectMany(a => a.MedicalServiceDetails.Select(d => new ShiftServiceCashRow
                    {
                        DoctorId = a.DoctorId,
                        MedicalServiceId = d.MedicalServiceId,
                        Name = d.MedicalService!.Name,

                        CashPrice = d.PatientAmount,
                        OriginalPrice = d.TotalPrice,
                        InsuranceAmount = d.InsuranceAmount,
                        IsInsurance = d.InsuranceCompanyId != null
                    }));

                // ================== Emergency ==================
                var emergencyVisits = await _unitOfWork.Repository<EmergencyVisit>()
                    .Query(e => e.ShiftId == shift.Id)
                    .Include(e => e.MedicalServiceDetails)
                        .ThenInclude(d => d.MedicalService)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var emergencyServices = emergencyVisits
                    .SelectMany(e => e.MedicalServiceDetails.Select(d => new ShiftServiceCashRow
                    {
                        DoctorId = e.DoctorId,
                        MedicalServiceId = d.MedicalServiceId,
                        Name = d.MedicalService!.Name,

                        CashPrice = d.PatientAmount,
                        OriginalPrice = d.TotalPrice,
                        InsuranceAmount = d.InsuranceAmount,
                        IsInsurance = d.InsuranceCompanyId != null
                    }));

                // ================== Lab ==================
                var labOrders = await _unitOfWork.Repository<LabOrder>()
                    .Query(l =>
                        l.ShiftId == shift.Id &&
                        l.Status != LabStatus.Cancelled)
                    .Include(l => l.MedicalServiceDetails)
                        .ThenInclude(d => d.MedicalService)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var labServices = labOrders
                    .SelectMany(l => l.MedicalServiceDetails.Select(d => new ShiftServiceCashRow
                    {
                        DoctorId = null,
                        MedicalServiceId = d.MedicalServiceId,
                        Name = d.MedicalService!.Name,

                        CashPrice = d.PatientAmount,
                        OriginalPrice = d.TotalPrice,
                        InsuranceAmount = d.InsuranceAmount,
                        IsInsurance = d.InsuranceCompanyId != null
                    }));

                // ================== Radiology ==================
                var radiologyOrders = await _unitOfWork.Repository<RadiologyOrder>()
                    .Query(r =>
                        r.ShiftId == shift.Id &&
                        r.Status != RadiologyStatus.Cancelled)
                    .Include(r => r.MedicalServiceDetails)
                        .ThenInclude(d => d.MedicalService)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var radiologyServices = radiologyOrders
                    .SelectMany(r => r.MedicalServiceDetails.Select(d => new ShiftServiceCashRow
                    {
                        DoctorId = null,
                        MedicalServiceId = d.MedicalServiceId,
                        Name = d.MedicalService!.Name,

                        CashPrice = d.PatientAmount,
                        OriginalPrice = d.TotalPrice,
                        InsuranceAmount = d.InsuranceAmount,
                        IsInsurance = d.InsuranceCompanyId != null
                    }));

                var allServices = appointmentServices
                    .Concat(emergencyServices)
                    .Concat(labServices)
                    .Concat(radiologyServices);

                var liveServices = allServices
                    .GroupBy(x => new
                    {
                        x.DoctorId,
                        x.MedicalServiceId,
                        x.Name
                    })
                    .Select(g => new ShiftMedicalServiceResponse
                    {
                        DoctorId = g.Key.DoctorId,
                        MedicalServiceId = g.Key.MedicalServiceId,
                        MedicalServiceName = g.Key.Name,

                        Count = g.Count(),

                        Price = g.Sum(x => x.CashPrice) / g.Count(),
                        TotalPrice = g.Sum(x => x.CashPrice),

                        OriginalPrice = g.First().OriginalPrice,
                        InsuranceAmount = g.Sum(x => x.InsuranceAmount),
                        IsInsurance = g.Any(x => x.IsInsurance)
                    })
                    .ToList();

                return ApiResponse<ShiftResponse>.Success(
                    AppErrors.Success,
                    new ShiftResponse
                    {
                        Id = shift.Id,
                        OpenedAt = shift.OpenedAt,
                        ClosedAt = null,
                        ClosedBy = null,
                        TotalAmount = liveServices.Sum(x => x.TotalPrice),
                        MedicalServices = liveServices
                    });
            }
            catch
            {
                return ApiResponse<ShiftResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<Shift> GetOrCreateOpenShiftAsync(CancellationToken cancellationToken)
        {
            var openShift = await _unitOfWork.Repository<Shift>()
                .Query(s => s.IsOpen)
                .FirstOrDefaultAsync(cancellationToken);

            if (openShift != null)
                return openShift;

            var shift = new Shift
            {
                OpenedAt = DateTime.UtcNow,
                IsOpen = true,
                TotalAmount = 0
            };

            await _unitOfWork.Repository<Shift>()
                .AddAsync(shift, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return shift;
        }

        private static AppointmentResponse MapToResponse(Appointment a)
        {
            var firstService = a.MedicalServiceDetails
                .Select(ms => ms.MedicalService)
                .FirstOrDefault();

            var totalPrice = a.MedicalServiceDetails
                .Where(ms => ms.MedicalService != null)
                .Sum(ms => ms.MedicalService!.Price);

            return new AppointmentResponse
            {
                Id = a.Id,
                AppointmentDate = a.AppointmentDate,
                AppointmentTime = a.AppointmentDate?.ToString("HH:mm") ?? string.Empty,
                AppointmentNumber = a.AppointmentNumber,

                Status = a.Status.GetArabicValue(),
                Type = a.Type.GetArabicValue(),

                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                PatientPhone = a.Patient.Phone,

                DoctorId = a.DoctorId,
                DoctorName = a.Doctor?.FullName,

                MedicalServiceName = firstService?.Name ?? string.Empty,
                MedicalServicePrice = totalPrice,

                CheckInTime = a.CheckInTime,
                StartTime = a.StartTime,
                EndTime = a.EndTime,

                EncounterId = a.EncounterId,
                Reason = a.CancellationReason
            };
        }
    }
}
