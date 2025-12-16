using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class ManufacturingOrder : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public decimal RequiredQuantity { get; set; }
        public decimal? ProducedQuantity { get; set; }
        public DateTime? PlannedStartDate { get; set; }
        public DateTime? PlannedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public bool IsUrgent { get; set; }
        public ManufacturingOrderStatus OrderStatus { get; set; }
        public string CurrentOperationName { get; set; } = string.Empty;
        public decimal? EfficiencyPercentage { get; set; }
        public decimal OperatingExpenses { get; set; }
        public decimal LaborCost { get; set; }
        public int? DailyRestrictionId { get; set; }
        public DailyRestriction? DailyRestriction { get; set; }
        public ICollection<ManufacturingOrderItem> ManufacturingOrderItems { get; set; } = new List<ManufacturingOrderItem>();
        public ICollection<ManufacturingOrderOperation> Operations { get; set; } = new List<ManufacturingOrderOperation>();
    }

    public class ManufacturingOrderItem : BaseEntity
    {
        public int ManufacturingOrderId { get; set; }
        public ManufacturingOrder ManufacturingOrder { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public int UnitId { get; set; }
        public ItemUnit Unit { get; set; }
        public decimal QuantityRequired { get; set; }
        public decimal? LossPercentage { get; set; }
        public decimal QuantityEffective => QuantityRequired * (1 + (LossPercentage ?? 0) / 100);
        public string Notes { get; set; }
    }

    public class ManufacturingOrderOperation : BaseEntity
    {
        public int ManufacturingOrderId { get; set; }
        public ManufacturingOrder ManufacturingOrder { get; set; }

        public int OperationId { get; set; }
        public string OperationName { get; set; }

        public ProductionOperationTemplate Operation { get; set; }

        public int Sequence { get; set; }
        public double? ExpectedHours { get; set; }

        public ManufacturingOperationStatus Status { get; set; } = ManufacturingOperationStatus.Pending;
        public DateTime? StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
    }
}
