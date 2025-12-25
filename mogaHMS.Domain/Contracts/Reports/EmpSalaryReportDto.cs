using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class EmpSalaryReportDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal? BasicSalary { get; set; }
        public decimal? Deductions { get; set; }
        public decimal? NetSalary { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Insurance { get; set; }

        public decimal? Allowances { get; set; }

        public decimal? Punishments { get; set; }

        public decimal AttendanceAdjustment { get; set; }

    }
}
