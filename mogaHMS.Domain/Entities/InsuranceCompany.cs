using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class InsuranceCompany : BaseEntity
    {
        public int AccountTreeId { get; set; }
        public AccountTree Account { get; set; } = default!;

        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;

        public string? Phone { get; set; }
        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<InsurancePlan> Plans { get; set; } = new HashSet<InsurancePlan>();
    }
    public class InsurancePlan : BaseEntity
    {
        public int InsuranceCompanyId { get; set; }
        public InsuranceCompany InsuranceCompany { get; set; } = default!;

        public string? ContractName { get; set; }

        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public decimal DefaultCoveragePercentage { get; set; }
        public decimal DefaultPatientSharePercentage { get; set; }

        public bool RequiresApproval { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<InsuranceCategory> Categories { get; set; }= new HashSet<InsuranceCategory>();

    }
    public class InsuranceCategory : BaseEntity
    {
        public int InsurancePlanId { get; set; }
        public InsurancePlan InsurancePlan { get; set; } = default!;

        public string Name { get; set; } = default!;

        public decimal CoveragePercentage { get; set; }
        public decimal PatientSharePercentage { get; set; }

        public bool IsActive { get; set; } = true;
    }
    public class PatientInsurance : BaseEntity
    {
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = default!;

        public int? InsuranceCompanyId { get; set; }
        public InsuranceCompany InsuranceCompany { get; set; } = default!;

        public int? InsurancePlanId { get; set; }
        public InsurancePlan InsurancePlan { get; set; } = default!;

        public int? InsuranceCategoryId { get; set; }
        public InsuranceCategory? InsuranceCategory { get; set; }

        public string PolicyNumber { get; set; } = default!;

        public bool IsPrimary { get; set; } = true;
        public bool IsActive { get; set; } = true;
    }
}
