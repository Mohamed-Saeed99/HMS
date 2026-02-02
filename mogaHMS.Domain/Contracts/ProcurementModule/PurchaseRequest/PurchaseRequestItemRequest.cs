using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.ProcurementModule.PurchaseRequest
{
    public class PurchaseRequestItemRequest
    {
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public string? Notes { get; set; }
    }

    public class PurchaseRequestItemResponse
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public string? Notes { get; set; }
    }
}
