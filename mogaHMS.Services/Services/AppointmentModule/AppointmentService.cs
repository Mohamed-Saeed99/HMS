using mogaHMS.Domain.Contracts.Appointments;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AppointmentModule
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncounterCodeGenerator _encounterCodeGenerator;

        public AppointmentService(
            IUnitOfWork unitOfWork,
            IEncounterCodeGenerator encounterCodeGenerator)
        {
            _unitOfWork = unitOfWork;
            _encounterCodeGenerator = encounterCodeGenerator;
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


        public async Task<ApiResponse<string>> CreateAsync(CreateAppointmentRequest request,CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var patientRepo = _unitOfWork.Repository<Patient>();

                var patient = await patientRepo.Query(p => p.Phone == request.PatientPhone).FirstOrDefaultAsync(cancellationToken);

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

                var encounterCode = await _encounterCodeGenerator.GenerateAsync(EncounterType.Outpatient, cancellationToken);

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
                    EncounterId = encounter.Id
                };

                await _unitOfWork.Repository<Appointment>().AddAsync(appointment, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                if (request.MedicalServiceIds == null || !request.MedicalServiceIds.Any())
                    return ApiResponse<string>.Failure(AppErrors.InvalidInput);

                var serviceDetails = request.MedicalServiceIds.Select(serviceId =>
                    new MedicalServiceDetail
                    {
                        AppointmentId = appointment.Id,
                        MedicalServiceId = serviceId,
                        AppointmentDate = DateTime.UtcNow
                    }).ToList();

                await _unitOfWork.Repository<MedicalServiceDetail>().AddRangeAsync(serviceDetails, cancellationToken);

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

        private static AppointmentResponse MapToResponse(Appointment a)
        {
            return new AppointmentResponse
            {
                Id = a.Id,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status.GetArabicValue(),
                Type = a.Type.GetArabicValue(),

                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                PatientPhone = a.Patient.Phone,

                DoctorId = a.DoctorId,
                DoctorName = a.Doctor?.FullName,

                MedicalServiceName = a.MedicalService?.Name ?? "",
                MedicalServicePrice = a.MedicalService?.Price ?? 0,
                CheckInTime = a.CheckInTime,
                StartTime = a.StartTime,
                EndTime = a.EndTime,

                EncounterId = a.EncounterId
            };
        }
    }
}
