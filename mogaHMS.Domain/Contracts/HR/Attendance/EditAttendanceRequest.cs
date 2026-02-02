using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.Attendance
{
    public class EditAttendanceRequest
    {
        public double? TotalDays { get; set; }
        public double? AdditionalDiscount { get; set; }
        public double? NetDays { get; set; }
    }
}
