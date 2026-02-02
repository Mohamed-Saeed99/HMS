using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Appointments
{
    public class ShiftResponse
    {
        public int Id { get; set; }
        public DateTime OpenedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? ClosedBy { get; set; }
        public List<ShiftMedicalServiceResponse> MedicalServices { get; set; } = [];
    }

    public class ShiftMedicalServiceResponse
    {
        public int Id { get; set; }
        public int? MedicalServiceId { get; set; }
        public string? MedicalServiceName { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public int Count { get; set; }
        public decimal? Price { get; set; }
        public bool IsInsurance { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? InsuranceAmount { get; set; }

        public decimal? TotalPrice { get; set; }
    }

    public class ShiftServiceCashRow
    {
        public int? DoctorId { get; set; }
        public int MedicalServiceId { get; set; }
        public string Name { get; set; } = default!;

        public decimal CashPrice { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal InsuranceAmount { get; set; }
        public bool IsInsurance { get; set; }
    }


}
