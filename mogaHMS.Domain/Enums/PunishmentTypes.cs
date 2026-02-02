using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum PunishmentTypes
    {
        [EnumMember(Value = "Warning")]
        Warning, // لفت نظر

        [EnumMember(Value = "Deduction")]
        Deduction // خصم
    }
}
