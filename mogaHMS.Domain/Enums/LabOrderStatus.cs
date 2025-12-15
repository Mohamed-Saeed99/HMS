using System.Runtime.Serialization;

namespace mogaHMS.Domain.Enums;

public enum LabOrderStatus
{
    [EnumMember(Value = "تم الطلب")]
    Requested = 1,

    [EnumMember(Value = "تم سحب العينة")]
    SampleCollected = 2,

    [EnumMember(Value = "قيد التحليل")]
    InProcess = 3,

    [EnumMember(Value = "النتائج جاهزة")]
    ResultReady = 4,

    [EnumMember(Value = "تم اعتماد النتيجة")]
    Approved = 5,

    [EnumMember(Value = "ملغي")]
    Cancelled = 6
}
