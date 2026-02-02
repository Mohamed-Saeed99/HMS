using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.MaterialIssues
{
    public class MaterialIssuePermissionResponse : BaseEntity
    {
        public string PermissionNumber { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? PermissionDate { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        //public int? JobDepartmentId { get; set; }
        //public string? JobDepartmentName { get; set; }
        public string? Notes { get; set; }
        public List<MaterialIssueItemResponse> Items { get; set; } = new();

        public int? DisbursementRequestId { get; set; }
        public string? DisbursementRequestNumber { get; set; }
        public bool IsDeleted { get; set; }
        public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();

        // new 
        public int? TargetId { get; set; }
        public string? TargetName { get; set; }
        public string? Type { get; set; }
        public bool IsAutoIssue { get; set; }
    }

    public class MaterialIssueItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public List<MaterialIssueBatchResponse>? Batches { get; set; }
    }

    public class MaterialIssueBatchResponse
    {
        public int BatchId { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }
}
