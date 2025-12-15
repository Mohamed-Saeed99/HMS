using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Radiology
{
    public class CreateRadiologyOrderRequest
    {
        public int EncounterId { get; set; }
        public List<int> RadiologyTestIds { get; set; } = new();
    }
}
