using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string ProductName { get; set; }
        public int UnitId { get; set; }
        public int ItemId { get; set; }
        public int? GroupId { get; set; }
        public Item Item { get; set; }
        public ItemUnit Unit { get; set; }
        public ItemGroup? Group { get; set; }
        public ICollection<BillOfMaterial> BillOfMaterials { get; set; } = new List<BillOfMaterial>();
        public ICollection<ProductionOperationTemplate> Operations { get; set; } = new List<ProductionOperationTemplate>();
    }

    public class BillOfMaterial : BaseEntity
    {

        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public int UnitId { get; set; }
        public ItemUnit Unit { get; set; }
        public decimal Quantity { get; set; }
        public decimal? LossPercentage { get; set; }
        public string? Notes { get; set; }
    }

    public class ProductionOperationTemplate : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public string OperationName { get; set; }
        public int Sequence { get; set; }
        public double? ExpectedHours { get; set; }
    }

}
