using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Entities;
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
        public DateTime? AppointmentDate { get; set; }
        public int RadiologyNumber { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string? PatientPhone { get; set; }

        public string Status { get; set; } = string.Empty;

        public PaymentMethodType? PaymentMethod { get; set; }
        public BillingStatus BillingStatus { get; set; }

        public string MedicalServiceName { get; set; }
        public decimal? MedicalServicePrice { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class RadiologyOrderDetailsResponse
    {
        public int Id { get; set; }
        public int RadiologyNumber { get; set; }

        // Patient
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string? PatientPhone { get; set; }

        // Status
        public string Status { get; set; } = string.Empty;
        public RadiologyStatus RawStatus { get; set; }

        // Billing
        public PaymentMethodType? PaymentMethod { get; set; }
        public BillingStatus BillingStatus { get; set; }

        // Timing
        public DateTime CreatedOn { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? EndTime { get; set; }

        // Services
        public List<RadiologyOrderServiceDto> Services { get; set; } = new();

        // Results
        public List<RadiologyResultDto> Results { get; set; } = new();
    }

    public class RadiologyOrderServiceDto
    {
        public int MedicalServiceDetailId { get; set; }
        public int MedicalServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

    }

    public class RadiologyResultDto
    {
        public int MedicalServiceDetailId { get; set; }

        public string ServiceName { get; set; } = string.Empty;


        public bool? IsAbnormal { get; set; }
        public DateTime ResultDate { get; set; }

        public List<RadiologyResultAttachmentDto> Attachments { get; set; }
            = new();
    }
    public class RadiologyResultAttachmentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}
