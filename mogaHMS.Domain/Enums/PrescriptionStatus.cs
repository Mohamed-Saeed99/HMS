using System.Runtime.Serialization;

namespace mogaHMS.Domain.Enums;

public enum PrescriptionStatus
{
    [EnumMember(Value = "مسودة")]
    Draft = 1,

    [EnumMember(Value = "مرسلة للصيدلية")]
    SentToPharmacy = 2,

    [EnumMember(Value = "تم الصرف جزئي")]
    PartiallyDispensed = 3,

    [EnumMember(Value = "تم الصرف بالكامل")]
    Dispensed = 4,

    [EnumMember(Value = "ملغية")]
    Cancelled = 5
}