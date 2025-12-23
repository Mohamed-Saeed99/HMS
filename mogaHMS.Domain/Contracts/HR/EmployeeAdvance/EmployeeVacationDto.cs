using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.EmployeeAdvance
{
    public class EmployeeVacationDto
    {
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int? VacationId { get; set; }
        public VacationType? Type { get; set; }
        public string? Notes { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? LastDayWork { get; set; }
        public int? Period { get; set; }
        public string? WorkflowStatusNameEN { get; set; }
        public string? WorkflowStatusNameAR { get; set; }
        public int? WorkflowStatusId { get; set; } = (int)HRWorkflowStatus.Pending; public bool IsAlternativeAvailable { get; set; }
        public int? TotalCount { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
