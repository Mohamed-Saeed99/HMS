using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class GetStoreIssuedReportRequest
    {
        public int StoreId { get; set; }
        public string? Type { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class StoreIssuedReportResult
    {
        public string StoreName { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal TotalIssuedQuantity { get; set; }
        public decimal TotalIssuedValue { get; set; }
        public List<StoreIssuedItemResponse> Items { get; set; } = new();
    }

    public class StoreIssuedItemResponse
    {
        public DateTime? Date { get; set; }
        public string PermissionNumber { get; set; } = string.Empty;
        public string? DocumentNumber { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string IssueType { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
