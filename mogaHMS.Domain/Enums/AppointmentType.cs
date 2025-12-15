using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum AppointmentType
    {
        [EnumMember(Value = "كشف")]
        General,

        [EnumMember(Value = "استشارة")]
        Consultation,

        [EnumMember(Value = "متابعة")]
        FollowUp
    }

}
