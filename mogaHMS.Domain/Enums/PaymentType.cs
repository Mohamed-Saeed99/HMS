using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum PaymentType
    {
        [EnumMember(Value = "Cash")]
        Cash,
        [EnumMember(Value = "Credit")]
        Credit
    }
}
