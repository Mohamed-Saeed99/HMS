using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Appointments
{
    public class ClosedShiftResponse
    {
        public List<MedicalServiceCountResponse> MedicalServices { get; set; } = new();
        public decimal? TotalAmount { get; set; }
        public string ClosedBy { get; set; } = string.Empty;
        public DateTime? ClosedAt { get; set; }
    }
    public class MedicalServiceCountResponse
    {
        public int? MedicalServiceId { get; set; }
        public string? MedicalServiceName { get; set; }
        public int Count { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? Price { get; set; }
    }
}
