using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class ReceiptPermissionItem
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; } = default!;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ProductionDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public ReceiptPermission ReceiptPermission { get; set; } = default!;
        public int ReceiptPermissionId { get; set; }
    }
}
