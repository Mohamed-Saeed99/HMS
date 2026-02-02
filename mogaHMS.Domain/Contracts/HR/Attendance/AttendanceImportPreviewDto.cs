using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.Attendance
{
    public class AttendanceImportPreviewDto
    {
        public int? StaffId { get; set; }
        public string? StaffName { get; set; }
        public bool StaffExists { get; set; } = true;

        public string? Code { get; set; }

        public int? BranchId { get; set; }
        public string? BranchName { get; set; }

        public string? VisaCode { get; set; }
        public string? FullName { get; set; }

        public double? ShiftHours { get; set; }
        public double? DaysNumber { get; set; }
        public double? RequiredHours { get; set; }
        public double? FingerprintHours { get; set; }
        public double? ActualDays { get; set; }
        public double? OfficalHolidays { get; set; }
        public double? Fridays { get; set; }
        public double? TotalDays { get; set; }
        public double? AdditionalOrDiscount { get; set; }
        public double? NetDays { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
