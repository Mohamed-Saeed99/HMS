using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class StoreMovementResponse
    {
        public int? MainGroupId { get; set; }
        public string? MainGroupName { get; set; }
        public string? LastReceiptPermissionNumber { get; set; }
        public string? MaterialIssuePermissionNumber { get; set; }

        public List<ItemGroupsResponse> ItemGroups { get; set; } = [];
    }

    public class ItemGroupsResponse
    {
        public int? ItemGroupId { get; set; }
        public string? ItemGroupName { get; set; }
        public List<ItemMovementResponse> Items { get; set; } = [];
    }

    public class ItemMovementResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
        public decimal ReceivedBalance { get; set; }
        public decimal IssueBalance { get; set; }
        public decimal TotalBalance { get; set; }
        public decimal NormalReceipts { get; set; }       // مشتريات عادية
        public decimal ReturnReceipts { get; set; }       // مرتجعات
        public decimal SalesIssues { get; set; }          // مبيعات
        public decimal OtherIssues { get; set; }
    }
}
