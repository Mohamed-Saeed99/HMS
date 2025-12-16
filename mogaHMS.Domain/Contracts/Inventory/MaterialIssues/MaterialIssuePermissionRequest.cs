using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.MaterialIssues
{
    public class MaterialIssuePermissionRequest
    {
        public DateTime? PermissionDate { get; set; }
        public int StoreId { get; set; }
        //public int? JobDepartmentId { get; set; }
        public string? Notes { get; set; }
        public int? DisbursementRequestId { get; set; }
        public List<MaterialIssueItemRequest> Items { get; set; } = [];

        public string Type { get; set; } = string.Empty;
        public int? TargetId { get; set; }
        public bool IsAutoIssue { get; set; } = false;
    }

    public class MaterialIssueItemRequest
    {
        public int ItemId { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
