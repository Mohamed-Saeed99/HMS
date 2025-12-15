using mogaHMS.Domain.Contracts.Patients;
using mogaHMS.Domain.Interfaces.Patients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.PatientModule
{
    public class PatientFactory : IPatientFactory
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientFactory(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Patient> GetOrCreateAsync(CreatePatientContext context, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.Repository<Patient>();

            Patient? patient = null;

            if (!string.IsNullOrWhiteSpace(context.NationalId))
            {
                patient = await repo
                    .Query(p => p.NationalId == context.NationalId)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (patient == null && !string.IsNullOrWhiteSpace(context.Phone))
            {
                patient = await repo
                    .Query(p => p.Phone == context.Phone)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (patient == null)
            {
                patient = new Patient
                {
                    FullName = context.FullName,
                    Phone = context.Phone,
                    NationalId = context.NationalId,
                    DateOfBirth = context.DateOfBirth,
                    Gender = context.Gender,
                    Address = context.Address,

                    EmergencyContact01 = context.EmergencyContact01,
                    EmergencyPhone01 = context.EmergencyPhone01,
                    EmergencyContact02 = context.EmergencyContact02,
                    EmergencyPhone02 = context.EmergencyPhone02,

                    InsuranceCompanyId = context.InsuranceCompanyId,
                    InsuranceCategoryId = context.InsuranceCategoryId,
                    InsuranceNumber = context.InsuranceNumber,

                    Status = PatientStatus.Active,
                    LastVisitDate = DateTime.UtcNow
                };

                await repo.AddAsync(patient, cancellationToken);
            }
            else
            {
                patient.FullName = context.FullName;
                patient.Phone ??= context.Phone;
                patient.Address ??= context.Address;
                patient.LastVisitDate = DateTime.UtcNow;

                repo.Update(patient);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            return patient;
        }
    }
}
