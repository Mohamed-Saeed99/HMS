using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class EmpInsuranceTaxReportDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string? Status { get; set; }
        public decimal? BasicSalary { get; set; }
        public decimal? InsurancePercent { get; set; }
        public decimal? InsuranceValue { get; set; }
        public decimal? TaxPercent { get; set; }
        public decimal? TaxValue { get; set; }
    }
}
