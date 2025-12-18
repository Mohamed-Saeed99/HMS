using mogaHMS.Domain.Contracts.ProcurementModule.PriceQuotation;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.ProcurementModule.PurchaseRequest
{
    public class PurchaseRequestRequest
    {
        public DateTime? RequestDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string Purpose { get; set; }
        public string? Notes { get; set; }

        public int StoreId { get; set; }
        public List<PurchaseRequestItemRequest> Items { get; set; } = [];
    }

    public class PurchaseRequestResponse : BaseEntity
    {
        public string RequestNumber { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string Purpose { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public string Status { get; set; }
        public string? Notes { get; set; }

        public List<PurchaseRequestItemResponse> Items { get; set; } = [];
        public PriceQuotationResponse? PriceQuotation { get; set; }

    }
}
