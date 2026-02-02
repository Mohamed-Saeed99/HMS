using mogaHMS.Domain.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    [Table("PriceQuotationItems", Schema = SchemaNames.Procurement)]
    public class PriceQuotationItem
    {
        public int Id { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Notes { get; set; }


        public int PriceQuotationId { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; } = default!;
        public PriceQuotation PriceQuotation { get; set; } = default!;
    }
}
