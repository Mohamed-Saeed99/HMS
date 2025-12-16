using mogaHMS.Domain.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    [Table("PurchaseRequestItems", Schema = SchemaNames.Procurement)]
    public class PurchaseRequestItem
    {
        public int Id { get; set; }
        public decimal Quantity { get; set; }
        public string? Notes { get; set; }


        public int PurchaseRequestId { get; set; }
        public int ItemId { get; set; }
        public PurchaseRequest PurchaseRequest { get; set; } = default!;
        public Item Item { get; set; } = default!;
    }
}
