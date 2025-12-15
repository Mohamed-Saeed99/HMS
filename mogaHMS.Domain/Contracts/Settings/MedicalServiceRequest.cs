using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class MedicalServiceRequest
    {
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public string Type { get; set; }
        public List<DayOfWeek> WeekDays { get; set; } = [];

        public int? DepartmentId { get; set; }
    }
}
