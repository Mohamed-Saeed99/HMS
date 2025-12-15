using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Patients
{
    public class CreatePatientContext
    {
        public string FullName { get; set; } = default!;
        public string? Phone { get; set; }
        public string? NationalId { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? Address { get; set; }

        public string? EmergencyContact01 { get; set; }
        public string? EmergencyPhone01 { get; set; }
        public string? EmergencyContact02 { get; set; }
        public string? EmergencyPhone02 { get; set; }

        public int? InsuranceCompanyId { get; set; }
        public int? InsuranceCategoryId { get; set; }
        public string? InsuranceNumber { get; set; }
    }

}
