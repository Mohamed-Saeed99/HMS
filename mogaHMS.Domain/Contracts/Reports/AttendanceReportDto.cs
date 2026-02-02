using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class AttendanceReportDto
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }

        public double? ShiftHours { get; set; }
        public double? DaysNumbers { get; set; }
        public double? RequiredHours { get; set; }
        public double? FingerprintHours { get; set; }
        public double? ActualDays { get; set; }
        public double? OfficalHolidays { get; set; }
        public double? Fridays { get; set; }
        public double? TotalDays { get; set; }
        public double? AdditionalOrDiscount { get; set; }
        public double? NetDays { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
