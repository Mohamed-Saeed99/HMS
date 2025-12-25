using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class MainGroupResult
    {
        public int? MainGroupId { get; set; }
        public string? MainGroupName { get; set; }
        public int? StoreId { get; set; }
        public string? StoreName { get; set; }

        public List<ItemsOrderLimitResponse> ItemGroups { get; set; } = [];
    }
    public class ItemsOrderLimitResponse
    {
        public int? ItemGroupId { get; set; }
        public string? ItemGroupName { get; set; }
        public List<ItemLimitsResponse> Items { get; set; } = [];
    }

    public class ItemLimitsResponse
    {
        public int? ItemId { get; set; }
        public string? ItemName { get; set; }
        public decimal? OrderLimit { get; set; }
        public decimal? Balance { get; set; }
    }
}
