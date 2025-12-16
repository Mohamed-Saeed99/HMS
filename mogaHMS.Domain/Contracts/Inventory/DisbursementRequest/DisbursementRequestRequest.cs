using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.DisbursementRequest
{
    public class DisbursementRequestRequest
    {
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }
        //public int? JobDepartmentId { get; set; }
        public List<DisbursementRequestItemRequest> Items { get; set; } = [];

        public DisbursementRequestType Type { get; set; }
        public int TargetId { get; set; }
    }

    public class DisbursementRequestItemRequest
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
    }
}
