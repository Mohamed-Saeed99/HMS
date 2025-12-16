using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class MaterialIssuePermission : BaseEntity
    {
        public string PermissionNumber { get; set; } = string.Empty;
        public DateTime? PermissionDate { get; set; }
        public string? DocumentNumber { get; set; }
        public string? Notes { get; set; }


        public int StoreId { get; set; }
        // public int? JobDepartmentId { get; set; }
        public int? DisbursementRequestId { get; set; }
        public int? DailyRestrictionId { get; set; }


        public DisbursementRequest? DisbursementRequest { get; set; } = default!;
        public Store Store { get; set; } = default!;
        public DailyRestriction DailyRestriction { get; set; } = default!;
        //public JobDepartment? JobDepartment { get; set; } = default!;
        public ICollection<MaterialIssueItem> Items { get; set; } = new List<MaterialIssueItem>();

        // new 
        public MaterialIssueType Type { get; set; }
        public int? TargetId { get; set; }
        public bool IsAutoIssue { get; set; } = false;
    }

    public class MaterialIssueItem
    {
        public int Id { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        [MaxLength(100)]
        public string Unit { get; set; } = string.Empty;


        public int ItemId { get; set; }
        public int MaterialIssuePermissionId { get; set; }
        public Item Item { get; set; } = default!;
        public MaterialIssuePermission MaterialIssuePermission { get; set; } = default!;
        public ICollection<MaterialIssueBatch> Batches { get; set; } = new List<MaterialIssueBatch>();
    }

    public class MaterialIssueBatch : BaseEntity
    {
        public int MaterialIssueItemId { get; set; }
        public MaterialIssueItem MaterialIssueItem { get; set; } = default!;

        public int ItemBatchId { get; set; }
        public ItemBatch ItemBatch { get; set; } = default!;
        public string BatchNumber { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }
}
