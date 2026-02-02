using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum VacationType
    {
        [EnumMember(Value = "مرضية")]
        SickLeave,

        [EnumMember(Value = "طارئة")]
        EmergencyLeave,

        [EnumMember(Value = "زواج")]
        MarriageLeave,

        [EnumMember(Value = "وفاة")]
        BereavementLeave,

        [EnumMember(Value = "وضع")]
        MaternityLeave,

        [EnumMember(Value = "سنوية")]
        AnnualLeave,

        [EnumMember(Value = "سفر")]
        TravelLeave,

        [EnumMember(Value = "دراسية")]
        StudyLeave,

        [EnumMember(Value = "أبوة")]
        PaternityLeave,

        [EnumMember(Value = "راحة")]
        RestTime,           

        [EnumMember(Value = "شغل خارجي")]
        ExternalWork,      

        [EnumMember(Value = "تدريب")]
        Training,           

        [EnumMember(Value = "مؤتمر")]
        Conference,         

        [EnumMember(Value = "تطوع")]
        Volunteering       
    }
}
