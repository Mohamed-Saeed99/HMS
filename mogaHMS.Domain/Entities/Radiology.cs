namespace mogaHMS.Domain.Entities;

public class RadiologyOrder : BaseEntity
{
    public int EncounterId { get; set; }
    public RadiologyStatus Status { get; set; } = RadiologyStatus.Requested;

    public Encounter Encounter { get; set; } = default!;
    public ICollection<RadiologyOrderItem> Items { get; set; } = new HashSet<RadiologyOrderItem>();

}

public class RadiologyOrderItem : BaseEntity
{
    public int RadiologyOrderId { get; set; }
    public int RadiologyTestId { get; set; }

    public RadiologyTest RadiologyTest { get; set; } = default!;
    public RadiologyOrder RadiologyOrder { get; set; } = default!;
}

public class RadiologyTest : BaseEntity
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}
