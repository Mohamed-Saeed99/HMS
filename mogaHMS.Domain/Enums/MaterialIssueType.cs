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
        DoctorTransfer,

        [EnumMember(Value = "تحويل لمخزن آخر")]
        StoreTransfer,

        [EnumMember(Value = "هالك")]
        Waste,

        [EnumMember(Value = "صرف اقسام")]
        DepartmentTransfer,

        [EnumMember(Value = "عجز جرد")]
        ShortageFromStockCount,
    }
}
