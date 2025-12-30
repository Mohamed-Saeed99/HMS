using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.Stores
{
    public class InventoryStockCountRequest
    {
        public int StoreId { get; set; }
        public string? Notes { get; set; }

        public List<InventoryStockCountItemRequest> Items { get; set; }
    }

    public class InventoryStockCountItemRequest
    {
        public int ItemId { get; set; }
        public decimal ActualQuantity { get; set; }
    }

    public class StockSheetItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal SystemQuantity { get; set; }
    }

    public class InventoryCountResponse
    {
        public int Id { get; set; }

        public string? RestrictionNumber { get; set; }

        public DateTime Date { get; set; }

        public string? Description { get; set; }

        public bool IsApproved { get; set; }

        public decimal TotalDebit { get; set; }

        public decimal TotalCredit { get; set; }

        public decimal ShortageValue { get; set; }

        public decimal SurplusValue { get; set; }

        public string? CreatedBy { get; set; }

        public string StoreName { get; set; }
    }

}
