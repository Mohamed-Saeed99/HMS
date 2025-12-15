using mogaHMS.Domain.Contracts.Patients;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Patients
{
    public interface IPatientFactory
    {
        Task<Patient> GetOrCreateAsync(CreatePatientContext context, CancellationToken cancellationToken = default);
    }
}
