using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class Room : BaseEntity
{
    public int Number { get; set; }
    public RoomType Type { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public decimal DailyPrice { get; set; } = 0m;
    public int WardId { get; set; }
    public Ward Ward { get; set; } = default!;
    public ICollection<Bed> Beds { get; set; } = new HashSet<Bed>();
}

public enum RoomType
{
    Private,
    SemiPrivate,
    Shared
}

public enum RoomStatus
{
    [EnumMember(Value = "متاح")]
    Available,
    [EnumMember(Value = "محجوز")]
    NotAvailable,
    [EnumMember(Value = "صيانه")]
    UnderMaintenance,
}