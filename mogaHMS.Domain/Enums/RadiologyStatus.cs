using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums;

public enum RadiologyStatus
{
    [EnumMember(Value = "تم الطلب")]
    Requested = 1,

    [EnumMember(Value = "تم تحديد موعد")]
    Scheduled = 2,

    [EnumMember(Value = "تم الفحص")]
    Performed = 3,

    [EnumMember(Value = "التقرير جاهز")]
    ReportReady = 4,

    [EnumMember(Value = "تم اعتماد التقرير")]
    Approved = 5,

    [EnumMember(Value = "ملغي")]
    Cancelled = 6
}
