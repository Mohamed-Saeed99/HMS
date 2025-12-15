using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class LabOrder : BaseEntity
{
    public int EncounterId { get; set; }
    public LabOrderStatus Status { get; set; } = LabOrderStatus.Requested;

    public Encounter Encounter { get; set; } = default!;
    public ICollection<LabOrderItem> Items { get; set; } = new HashSet<LabOrderItem>();
}

public class LabOrderItem : BaseEntity
{
    public int LabOrderId { get; set; }
    public int LabTestId { get; set; }

    public LabOrder LabOrder { get; set; } = default!;
    public LabTest LabTest { get; set; } = default!;
}
public class LabTest : BaseEntity
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
}
