using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.Items
{
    public class ItemRequest
    {
        public string Name { get; set; }
        public decimal OrderLimit { get; set; }
        public decimal Cost { get; set; }
        //public long OpeningBalance { get; set; }
        public string Type { get; set; }
        public decimal SalesTax { get; set; }
        public decimal Price { get; set; }
        public bool HasBarcode { get; set; }

        public int UnitId { get; set; }
        public int GroupId { get; set; }

        public bool HasExpiryDate { get; set; }
    }
}
