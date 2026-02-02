using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class InsuranceCompanyCreateRequest
    {
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public List<InsurancePlanCreateRequest> Plans { get; set; } = new();
    }

    public class InsurancePlanCreateRequest
    {
        public int Id { get; set; }
        public string? ContractName { get; set; }

        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public decimal DefaultCoveragePercentage { get; set; }
        public decimal DefaultPatientSharePercentage { get; set; }

        public bool RequiresApproval { get; set; }

        public List<InsuranceCategoryRequest> Categories { get; set; } = new();
    }

    public class InsuranceCategoryRequest
    {
        public string Name { get; set; } = default!;
        public decimal CoveragePercentage { get; set; }
        public decimal PatientSharePercentage { get; set; }
    }

    public class InsuranceCompanyResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;

        public string? Phone { get; set; }
        public string? Email { get; set; }

        public bool IsActive { get; set; }
    }
    public class InsuranceCompanyDetailsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;

        public string? Phone { get; set; }
        public string? Email { get; set; }

        public bool IsActive { get; set; }
        public List<InsurancePlanResponse> Plans { get; set; } = new();
    }
    public class InsurancePlanResponse
    {
        public int Id { get; set; }
        public string? ContractName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public decimal DefaultCoveragePercentage { get; set; }
        public decimal DefaultPatientSharePercentage { get; set; }

        public bool RequiresApproval { get; set; }
        public bool IsActive { get; set; }

        public List<InsuranceCategoryResponse> Categories { get; set; } = new();
    }
public class InsuranceCategoryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal CoveragePercentage { get; set; }
    public decimal PatientSharePercentage { get; set; }
    public bool IsActive { get; set; }
}

}
