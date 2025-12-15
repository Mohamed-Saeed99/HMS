using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Appointments
{
    public class CreateEncounterOrdersRequest
    {
        public int EncounterId { get; set; }

        public List<int>? LabServiceIds { get; set; }
        public List<int>? RadiologyServiceIds { get; set; }

        public string? Notes { get; set; }
    }
}
