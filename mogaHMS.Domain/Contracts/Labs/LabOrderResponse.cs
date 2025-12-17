using mogaHMS.Domain.Entities;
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

        public int LabNumber { get; set; }

        public string PatientName { get; set; } = string.Empty;
        public string? PatientPhone { get; set; }

        public string Status { get; set; } = string.Empty;

        public PaymentMethodType? PaymentMethod { get; set; }
        public BillingStatus BillingStatus { get; set; }
        public List<LabOrderServiceDto> Services { get; set; } = new();

        public DateTime CreatedOn { get; set; }
    }

    public class LabOrderDetailsResponse
    {
        public int Id { get; set; }
        public int LabNumber { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string? PatientPhone { get; set; }

        public string Status { get; set; } = string.Empty;
        public LabStatus RawStatus { get; set; }

        public PaymentMethodType? PaymentMethod { get; set; }
        public BillingStatus BillingStatus { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? EndTime { get; set; }

        public List<LabOrderServiceDto> Services { get; set; } = new();

        public List<LabResultDto> Results { get; set; } = new();
    }
    public class LabOrderServiceDto
    {
        public int MedicalServiceDetailId { get; set; }
        public int MedicalServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;
    }
    public class LabResultDto
    {
        public int MedicalServiceDetailId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string? ResultValue { get; set; }
        public string? Unit { get; set; }
        public string? ReferenceRange { get; set; }
        public bool? IsAbnormal { get; set; }

        public DateTime? ResultDate { get; set; }
    }


}
