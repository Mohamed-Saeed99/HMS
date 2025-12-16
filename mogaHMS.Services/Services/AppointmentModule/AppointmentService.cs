using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using mogaHMS.Domain.Contracts.Appointments;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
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
        public AppointmentService(
            IUnitOfWork unitOfWork,
            IEncounterCodeGenerator encounterCodeGenerator,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _unitOfWork = unitOfWork;
            _encounterCodeGenerator = encounterCodeGenerator;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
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

        public async Task<ApiResponse<AppointmentResponse>> CreateAsync( CreateAppointmentRequest request, CancellationToken cancellationToken = default)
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

                if (request.MedicalServiceIds == null || !request.MedicalServiceIds.Any())
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<AppointmentResponse>.Failure(AppErrors.InvalidInput);
                }

                var firstServiceId = request.MedicalServiceIds.First();

                var departmentId = await _unitOfWork.Repository<MedicalService>()
                    .Query(ms => ms.Id == firstServiceId)
                    .Select(ms => ms.DepartmentId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (departmentId == 0)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<AppointmentResponse>.Failure(AppErrors.InvalidInput);
                }

                var today = DateTime.UtcNow.Date;

                var appointmentNumber = await _unitOfWork.Repository<Appointment>()
                    .Query(a =>
                        !a.IsDeleted &&
                        a.AppointmentDate.HasValue &&
                        a.AppointmentDate.Value.Date == today &&
                        a.MedicalServiceDetails.Any(ms =>
                            ms.MedicalService != null &&
                            ms.MedicalService.DepartmentId == departmentId
                        )
                    )
                    .CountAsync(cancellationToken) + 1;

                var encounterCode = await _encounterCodeGenerator
                    .GenerateAsync(EncounterType.Outpatient, cancellationToken);

                var encounter = new Encounter
                {
                    PatientId = patient.Id,
                    DoctorId = request.DoctorId,
                    Type = EncounterType.Outpatient,
                    EncounterCode = encounterCode
                };

                await _unitOfWork.Repository<Encounter>().AddAsync(encounter, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var appointment = new Appointment
                {
                    PatientId = patient.Id,
                    DoctorId = request.DoctorId,
                    AppointmentDate = DateTime.UtcNow,
                    Type = request.AppointmentType,
                    PaymentMethod = request.PaymentMethod,
                    Status = AppointmentStatus.Pending,
                    EncounterId = encounter.Id,
                    AppointmentNumber = appointmentNumber
                };

                await _unitOfWork.Repository<Appointment>().AddAsync(appointment, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var serviceDetails = request.MedicalServiceIds.Select(serviceId =>
                    new MedicalServiceDetail
                    {
                        AppointmentId = appointment.Id,
                        MedicalServiceId = serviceId,
                        AppointmentDate = DateTime.UtcNow
                    }).ToList();

                await _unitOfWork.Repository<MedicalServiceDetail>()
                    .AddRangeAsync(serviceDetails, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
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
                return ApiResponse<AppointmentSummaryResponse>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<ClosedShiftResponse>> CloseShiftAsync(CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var appointments = await _unitOfWork.Repository<Appointment>()
                    .Query(a =>
                        a.AppointmentDate <= DateTime.UtcNow &&
                        !a.IsClosed &&
                        a.Status != AppointmentStatus.Cancelled)
                    .Include(a => a.MedicalServiceDetails)
                        .ThenInclude(d => d.MedicalService)
                    .ToListAsync(cancellationToken);

                if (!appointments.Any())
                    return ApiResponse<ClosedShiftResponse>
                        .Failure(AppErrors.NoDataFound);

                var medicalServices = appointments
                    .SelectMany(a => a.MedicalServiceDetails)
                    .GroupBy(d => new
                    {
                        d.MedicalServiceId,
                        d.MedicalService.Name,
                        d.MedicalService.Price
                    })
                    .Select(g => new MedicalServiceCountResponse
                    {
                        MedicalServiceId = g.Key.MedicalServiceId,
                        MedicalServiceName = g.Key.Name,
                        Count = g.Count(),
                        Price = g.Key.Price,
                        TotalPrice = g.Count() * (g.Key.Price ?? 0)
                    })
                    .ToList();

                var totalAmount = medicalServices.Sum(x => x.TotalPrice);

                var user = _httpContextAccessor.HttpContext?.User;
                var appUser = await _userManager.GetUserAsync(user);
                var closedBy = appUser?.UserName ?? "غير معرف";

                var closedShift = new Shift
                {
                    TotalAmount = totalAmount,
                    ClosedAt = DateTime.UtcNow,
                    ClosedBy = closedBy,
                    OpenedAt = appointments.Min(a => a.AppointmentDate) ?? DateTime.UtcNow
                };

                await _unitOfWork.Repository<Shift>().AddAsync(closedShift, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                foreach (var ms in medicalServices)
                {
                    await _unitOfWork.Repository<ShiftMedicalService>().AddAsync(
                        new ShiftMedicalService
                        {
                            ShiftId = closedShift.Id,
                            MedicalServiceId = ms.MedicalServiceId,
                            MedicalServiceName = ms.MedicalServiceName,
                            Count = ms.Count,
                            Price = ms.Price,
                            TotalPrice = ms.TotalPrice
                        },
                        cancellationToken);
                }

                foreach (var appointment in appointments)
                {
                    appointment.IsClosed = true;
                    _unitOfWork.Repository<Appointment>().Update(appointment);
                }

                await _unitOfWork.Repository<Shift>().AddAsync(
                    new Shift
                    {
                        OpenedAt = DateTime.UtcNow,
                        TotalAmount = 0
                    },
                    cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<ClosedShiftResponse>.Success(
                    AppErrors.Success,
                    new ClosedShiftResponse
                    {
                        ClosedAt = closedShift.ClosedAt,
                        ClosedBy = closedShift.ClosedBy,
                        TotalAmount = totalAmount,
                        MedicalServices = medicalServices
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
                    .OrderByDescending(s => s.Id)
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

        public async Task<ApiResponse<ShiftResponse>> GetShiftByIdAsync(int id,CancellationToken cancellationToken = default)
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

                return ApiResponse<ShiftResponse>.Success(
                    AppErrors.Success,
                    new ShiftResponse
                    {
                        Id = shift.Id,
                        OpenedAt = shift.OpenedAt,
                        ClosedAt = shift.ClosedAt,
                        ClosedBy = shift.ClosedBy,
                        TotalAmount = shift.TotalAmount,
                        MedicalServices = shift.MedicalServices.Select(ms => new ShiftMedicalServiceResponse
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
                return ApiResponse<ShiftResponse>
                    .Failure(AppErrors.TransactionFailed);
            }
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
