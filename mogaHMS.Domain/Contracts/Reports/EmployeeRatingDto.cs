using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class EmployeeRatingDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string JobTitle { get; set; } = "";
        public string Department { get; set; } = "";
        public DateTime? HireDate { get; set; }
        public double? Rate { get; set; }
    }
}
