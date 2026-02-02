using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class EmpTurnoverReportDto
    {
        public List<EmpTurnoverRowDto> Employees { get; set; } = new();
        public int TotalEmployees { get; set; }
        public int ResignedEmployees { get; set; }
        public decimal TurnoverRate { get; set; }
    }

}
