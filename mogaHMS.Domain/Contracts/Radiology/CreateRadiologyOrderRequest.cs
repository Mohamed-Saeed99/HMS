using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Radiology
{
    public class CreateRadiologyOrderRequest
    {
        public string PatientName { get; set; } = default!;
        public string? PatientPhone { get; set; }
        public Gender Gender { get; set; }

        public PaymentMethodType? PaymentMethod { get; set; }

        public List<int> MedicalServiceIds { get; set; } = new();

        public int? InsuranceCompanyId { get; set; }
        public int? InsuranceCategoryId { get; set; }
        public string? InsuranceNumber { get; set; }

        public string? Notes { get; set; }
    }
    public class UpdateRadiologyStatusRequest
    {
        public RadiologyStatus Status { get; set; }
    }
    public class CancelRadiologyOrderRequest
    {
        public string CancellationReason { get; set; } = string.Empty;
    }

}
