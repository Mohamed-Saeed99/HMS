using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.ReceiptPermissions
{
    public class ReceiptPermissionResponse
    {
        public int Id { get; set; }
        public string PermissionNumber { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
        public DateTime? PermissionDate { get; set; }
        public string? Notes { get; set; }
        //public int SupplierId { get; set; }
        //public string SupplierName { get; set; } = string.Empty;
        public int? TargetId { get; set; }
        public string? TargetName { get; set; }
        public string? Type { get; set; }

        public int StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<ReceiptPermissionItemResponse> Items { get; set; } = new();

        public int? PurchaseOrderId { get; set; }
        public string? PurchaseOrderNumber { get; set; }

        public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();
        public bool IsPaid { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public List<ReceiptPaymentResponse> Payments { get; set; } = [];
        public bool IsDeleted { get; set; }
    }

    public class ReceiptPermissionItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int? UnitId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class ReceiptPaymentResponse
    {
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public string DocumentNumber { get; set; }
    }
}
