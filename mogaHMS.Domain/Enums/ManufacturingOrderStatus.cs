using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums
{
    public enum ManufacturingOrderStatus
    {
        Draft,
        Planned,
        InProgress,
        Paused,
        Completed,
        Cancelled
    }
}
