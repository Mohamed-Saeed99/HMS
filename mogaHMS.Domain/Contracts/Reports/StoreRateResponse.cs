using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class StoreRateResponse
    {
        public int MainGroupId { get; set; }
        public string MainGroupName { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public List<StoreRateItemGroupResponse> ItemGroups { get; set; } = [];
    }
    public class StoreRateItemGroupResponse
    {
        public int ItemGroupId { get; set; }
        public string ItemGroupName { get; set; }
        public List<StoreRateItemsResponse> Items { get; set; } = [];
    }

    public class StoreRateItemsResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Balance { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
