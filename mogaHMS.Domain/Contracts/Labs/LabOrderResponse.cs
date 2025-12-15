using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Labs
{
    public class LabOrderResponse
    {
        public int Id { get; set; }
        public int EncounterId { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedOn { get; set; }

        public List<LabOrderItemResponse> Items { get; set; } = new();
    }

    public class LabOrderItemResponse
    {
        public int LabTestId { get; set; }
        public string LabTestName { get; set; } = default!;
    }

}
