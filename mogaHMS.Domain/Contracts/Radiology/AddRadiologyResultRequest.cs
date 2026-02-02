using Microsoft.AspNetCore.Http;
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

        public bool? IsAbnormal { get; set; }
        public string? Diagnosis { get; set; }
        public string? Recommendations { get; set; }
        public int? PerformedById { get; set; }
        public List<IFormFile> Files { get; set; } = new();
    }

}
