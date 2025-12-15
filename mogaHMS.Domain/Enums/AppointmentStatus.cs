using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums;

public enum AppointmentStatus
{
    [EnumMember(Value = "قيد الانتظار")]
    Pending,
    [EnumMember(Value = "داخل العيادة")]
    CheckedIn,
    [EnumMember(Value = "ملغي")]
    Cancelled,
    [EnumMember(Value = "مكتمل")]
    Completed
}

