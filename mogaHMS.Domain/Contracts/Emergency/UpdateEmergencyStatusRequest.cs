using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Emergency
{
    public class UpdateEmergencyStatusRequest
    {
        public EmergencyStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}
