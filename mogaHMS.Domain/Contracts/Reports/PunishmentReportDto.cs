using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class PunishmentReportDto
    {
        public int PunishmentId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string PunishmentType { get; set; } = string.Empty;
        public string? DeductionReason { get; set; }
        public decimal? DeductionAmount { get; set; }
        public DateTime? PunishmentDate { get; set; }
        public string? Notes { get; set; }
    }
}
