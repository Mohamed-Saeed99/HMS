using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.Items
{
    public class ItemResponse : BaseEntity
    {
        public string Name { get; set; }
        public decimal OrderLimit { get; set; }
        public decimal Cost { get; set; }
        public long OpeningBalance { get; set; }
        public long CurrentBalance { get; set; }
        public string Type { get; set; }
        public decimal SalesTax { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAfterTax { get; set; }
        public bool HasBarcode { get; set; }
        public bool IsGroupHead { get; set; }

        public int? UnitId { get; set; }
        public string? UnitName { get; set; }

        public int? GroupId { get; set; }
        public string? GroupName { get; set; }

        public int? MainGroupId { get; set; }
        public string? MainGroupName { get; set; }
        public bool HasExpiryDate { get; set; }
        public List<ItemBatchResponse>? Batches { get; set; }

    }

    public class ItemCreatedResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ItemBatchResponse
    {
        public int Id { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ProductionDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal Quantity { get; set; }
        public bool IsExpired { get; set; }
        public int? DaysToExpire =>
            ExpiryDate.HasValue
                ? (ExpiryDate.Value.Date - DateTime.Now.Date).Days
                : null;

    }

    public class ItemStoreBalanceResponse
    {
        public int ItemId { get; set; }
        public int StoreId { get; set; }
        public decimal AvailableQuantity { get; set; }
    }
}
