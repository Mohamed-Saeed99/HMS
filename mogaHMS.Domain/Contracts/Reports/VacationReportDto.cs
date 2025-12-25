using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class VacationReportDto
    {
        public int VacationId { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; } = string.Empty;
        public string? JobTitle { get; set; } = string.Empty;
        public string? Department { get; set; } = string.Empty;
        public VacationType? Type { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? Period { get; set; }
        public string? Notes { get; set; }
    }
}
