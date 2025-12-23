using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum MaterialIssueType
    {
        [EnumMember(Value = "مستهلكات طبيب")]
        Doctor,

        [EnumMember(Value = "تحويل لمخزن آخر")]
        Transfer,

        [EnumMember(Value = "هالك")]
        Waste,

        [EnumMember(Value = "صرف اقسام")]
        Department,

    }
}
