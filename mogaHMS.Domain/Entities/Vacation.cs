using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Vacation : BaseEntity
    {
        public int VacationId { get; set; }
        public int StaffId { get; set; }

        public VacationType? Type { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? LastDayWork { get; set; }
        public int? Period { get; set; }
        public int? VacationMonth { get; set; }
        public int? WorkflowStatusId { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? LastJoinDate { get; set; }
        public string? Notes { get; set; }

        [ForeignKey(nameof(StaffId))]
        public virtual Staff Staff { get; set; } = null!;


    }
}
