using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Radiology
{
    public class AddRadiologyResultRequest
    {
        public int RadiologyOrderId { get; set; }
        public int MedicalServiceDetailId { get; set; }

        public string? ImageUrl { get; set; }
        public string? Report { get; set; }
        public string? Notes { get; set; }
    }

}
