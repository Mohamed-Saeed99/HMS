using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum AdmissionType
    {
        [EnumMember(Value = "طوارئ")]
        Emergency,

        [EnumMember(Value = "دخول مخطط")]
        Elective,

        [EnumMember(Value = "تحويل من الطوارئ")]
        ERTransfer,

        [EnumMember(Value = "تحويل من العناية المركزة")]
        ICUTransfer,

        [EnumMember(Value = "ملاحظة")]
        Observation
    }
}
