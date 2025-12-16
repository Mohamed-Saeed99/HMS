using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class DisbursementRequest : BaseEntity
    {
        public string Number { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }
        public PurchaseStatus Status { get; set; } = PurchaseStatus.Pending;

        //public int? JobDepartmentId { get; set; }
        //public JobDepartment? JobDepartment { get; set; } = default!;
        public DisbursementRequestType Type { get; set; }
        public int? TargetId { get; set; }

        public ICollection<DisbursementRequestItem> Items { get; set; } = new HashSet<DisbursementRequestItem>();
    }
}
