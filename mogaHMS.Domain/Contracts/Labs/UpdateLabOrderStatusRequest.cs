using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Labs
{
    public class UpdateLabOrderStatusRequest
    {
        public LabOrderStatus Status { get; set; }
    }
}
