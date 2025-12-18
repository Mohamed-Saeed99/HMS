using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.ProcurementModule.PriceQuotation
{
    public class PriceQuotationRequest
    {
        public DateTime? QuotationDate { get; set; }
        public int SupplierId { get; set; }
        public int PurchaseRequestId { get; set; }
        public string? Notes { get; set; }
        public List<PriceQuotationItemRequest> Items { get; set; } = [];
    }

    public class PriceQuotationResponse : BaseEntity
    {
        public string? QuotationNumber { get; set; }
        public DateTime? QuotationDate { get; set; }
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string? Notes { get; set; }
        public string? Status { get; set; }
        public decimal TotalAmount { get; set; }

        public int? PurchaseRequestId { get; set; }
        public string? PurchaseRequestNumber { get; set; }
        public List<PriceQuotationItemResponse> Items { get; set; } = [];
    }

    public class PriceQuotationItemRequest
    {
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Notes { get; set; }
    }

    public class PriceQuotationItemResponse
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Unit { get; set; }
        public string? Notes { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
