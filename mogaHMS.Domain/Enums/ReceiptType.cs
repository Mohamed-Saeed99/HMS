using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum ReceiptType
    {
        [EnumMember(Value = "استلام من مورد")]
        Supplier,

        [EnumMember(Value = "استلام من مخزن اخر")]
        StoreTransfer,

        [EnumMember(Value = "زيادة جرد")]
        InventoryIncrease,

        [EnumMember(Value = "مرتجع مبيعات")]
        SalesReturn,

        [EnumMember(Value = "تصنيع")]
        Manufacturing
    }
}
