using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class ItemMovementResult
    {
        public int ItemId { get; set; }
        public string? ItemName { get; set; }
        public string? ItemGroupName { get; set; }
        public string? ItemUnit { get; set; }
        public string? StoreName { get; set; }
        public decimal PreviousBalance { get; set; }
        public decimal TotalItemIssues { get; set; }
        public decimal TotalItemReceipts { get; set; }


        public List<IssueItemsResponse> ItemIssues { get; set; } = [];
        public List<ReceiptItemsResponse> ItemReceipts { get; set; } = [];
    }
    public class ReceiptItemsResponse
    {
        public string ReceiptNumber { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? Date { get; set; }
        public string? ReceiptType { get; set; }
        public decimal TotalReceiptsQuantity { get; set; } = 0M;
        public decimal TotalPrice { get; set; } = 0M;
        public string? SupplierName { get; set; }
        public decimal UnitPrice { get; set; }
    }
    public class IssueItemsResponse
    {
        public string IssueId { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? Date { get; set; }
        public string? IssueType { get; set; }
        public string? InvoiceNumber { get; set; }
        public decimal TotalIssuesQuantity { get; set; } = 0M;
        public decimal TotalPrice { get; set; } = 0M;
        public string? SupplierName { get; set; }

        public decimal UnitPrice { get; set; }
    }

    public class InactiveItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string? GroupName { get; set; }
        public string? UnitName { get; set; }
        public decimal CurrentBalance { get; set; }

        // التواريخ
        public DateTime? LastUsedDate { get; set; }
        public DateTime? LastInvoiceDate { get; set; }
        public DateTime? LastManufacturingDate { get; set; }

        // الإحصائيات
        public int SalesCountLastYear { get; set; }
        public decimal TotalSoldLastYear { get; set; }
        public int ManufacturingUsageCount { get; set; }
        public decimal TotalUsedInManufacturing { get; set; }

        // معلومات الخمول
        public string InactivityType { get; set; } = string.Empty;
        public int? DaysSinceLastUse { get; set; }

        // تصنيف إضافي
        public string ItemCategory
        {
            get
            {
                if (SalesCountLastYear > 0 && ManufacturingUsageCount > 0)
                    return "مشترك";
                else if (SalesCountLastYear > 0)
                    return "بيع فقط";
                else if (ManufacturingUsageCount > 0)
                    return "تصنيع فقط";
                else
                    return "غير مستخدم";
            }
        }
    }
}
