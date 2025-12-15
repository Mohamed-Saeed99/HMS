using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public sealed class InsuranceCompany : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? Code { get; set; }
        public DateOnly ContractStartDate { get; set; }
        public DateOnly ContractEndDate { get; set; }


        public ICollection<Patient> Patients { get; set; } = new HashSet<Patient>();
        public ICollection<InsuranceCategory> Categories { get; set; } = new HashSet<InsuranceCategory>();
    }
}
