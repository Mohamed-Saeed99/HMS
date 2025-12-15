using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Radiology
{
    public class RadiologyOrderResponse
    {
        public int Id { get; set; }
        public int EncounterId { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedOn { get; set; }

        public List<RadiologyOrderItemResponse> Items { get; set; } = new();
    }

    public class RadiologyOrderItemResponse
    {
        public int RadiologyTestId { get; set; }
        public string RadiologyTestName { get; set; } = default!;
    }

}
