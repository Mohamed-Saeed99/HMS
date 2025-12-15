using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum PatientStatus
    {
        [EnumMember(Value = "نشط")]
        Active = 1,

        [EnumMember(Value = "غير نشط")]
        Inactive = 2,

        [EnumMember(Value = "متوفي")]
        Deceased = 3,

        [EnumMember(Value = "أرشيف")]
        Archived = 4
    }
}
