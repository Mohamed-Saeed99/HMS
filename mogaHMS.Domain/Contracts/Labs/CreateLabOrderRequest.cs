using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Labs
{
    public class CreateLabOrderRequest
    {
        public int EncounterId { get; set; }
        public List<int> LabTestIds { get; set; } = new();
    }
}
