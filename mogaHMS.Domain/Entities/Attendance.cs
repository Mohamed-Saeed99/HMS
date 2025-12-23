using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Attendance : BaseEntity
    {
        public int StaffId { get; set; }
        public Staff Staff { get; set; } = default!;

        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public string? VisaCode { get; set; }

        public string? FullName { get; set; }
        public double? ShiftHours { get; set; }

        public double? DaysNumbers { get; set; }
        public double? RequiredHours { get; set; }
        public double? FinerprintHours { get; set; }
        public double? ActualDays { get; set; }
        public double? OfficalHolidays { get; set; }
        public double? Fridays { get; set; }
        public double? TotalDays { get; set; }
        public double? AdditionalOrDiscount { get; set; }

        public AttendanceStatus Status { get; set; }
        public double? NetDays { get; set; }
    }
}
