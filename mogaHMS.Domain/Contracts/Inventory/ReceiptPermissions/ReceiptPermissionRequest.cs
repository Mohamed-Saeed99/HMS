using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.ReceiptPermissions
{
    public class ReceiptPermissionRequest
    {
        public string DocumentNumber { get; set; }
        public DateTime? PermissionDate { get; set; }
        public List<ReceiptPermissionItemRequest> Items { get; set; } = [];
        public int StoreId { get; set; }
        //public int SupplierId { get; set; }
        public int? TargetId { get; set; }
        public ReceiptType ReceiptType { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string? Notes { get; set; }
    }

    public class ReceiptPermissionItemRequest
    {
        public int ItemId { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ProductionDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
