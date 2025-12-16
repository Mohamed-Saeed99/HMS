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
        [EnumMember(Value = "دخول مخطط")]
        Elective,

        [EnumMember(Value = "تحويل من الطوارئ")]
        ERTransfer,

        [EnumMember(Value = "دخول من العيادة الخارجية")]
        FromOutpatientClinic,

        [EnumMember(Value = "إعادة دخول للعيادة")]
        Readmission,

        [EnumMember(Value = "تحويل من مستشفى آخر")]
        ExternalTransfer,

        [EnumMember(Value = "دخول جراحي")]
        SurgicalAdmission,

        [EnumMember(Value = "ملاحظة")]
        Observation
    }
}
