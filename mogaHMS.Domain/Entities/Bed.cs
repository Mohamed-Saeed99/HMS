using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public sealed class Bed : BaseEntity
{
    public int Number { get; set; }
    public BedStatus Status { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = default!;
}
public enum BedStatus
{
    [EnumMember(Value = "متاح")]
    Available,
    [EnumMember(Value = "محجوز")]
    NotAvailable,
    [EnumMember(Value = "صيانه")]
    UnderMaintenance,
}