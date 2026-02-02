using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class MostSellingItems
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string MainGroupName { get; set; }
        public string ItemGroupName { get; set; }
        public int QuantitySold { get; set; }
        public decimal NumberInInvoices { get; set; }
        public decimal TotalSales { get; set; }
    }
}
