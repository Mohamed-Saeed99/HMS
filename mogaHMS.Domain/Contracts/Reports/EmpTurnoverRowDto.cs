using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class EmpTurnoverRowDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime? HireDate { get; set; }
        public DateTime? ResignationDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
