using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Admissions
{
    public class AdmissionResponse
    {
        public int Id { get; set; }

        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeDate { get; set; }

        public string Status { get; set; } = default!;
        public string AdmissionType { get; set; } = default!;

        public string? InitialDiagnosis { get; set; }
        public string? HealthStatus { get; set; }
        public string? Notes { get; set; }

        public bool HasCompanion { get; set; }
        public string? CompanionName { get; set; }
        public string? CompanionPhone { get; set; }
        public string? CompanionNationalId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = default!;
        public string? PatientPhone { get; set; }
        public string? PatientNationalId { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = default!;
        public int RoomId { get; set; }
        public int? RoomNumber { get; set; } = default!;
        public int BedId { get; set; }
        public int? BedNumber { get; set; } = default!;
        public int? WardId { get; set; }
        public string WardNumber { get; set; } = default!;
        public string? PaymentMethod { get; set; }
        public int? EncounterId { get; set; }
        public ICollection<AdmissionChargeResponse> Charges { get; set; } = new List<AdmissionChargeResponse>();
        public decimal TotalPrice { get; set; }
        public decimal TotalDoctorAmount { get; set; }


    }
    public class AdmissionChargeResponse
    {
        public int Id { get; set; }
        public int? MedicalServiceId { get; set; }
        public string? MedicalServiceName { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public DateTime CreatedOn { get; set; }
    }
    public class AdmissionSummaryResponse
    {
        public int CurrentInpatients { get; set; }
        public int BedOccupancyCount { get; set; }
        public decimal BedOccupancyRate { get; set; }
        public int AdmissionsToday { get; set; }
        public int DischargesToday { get; set; }
        public int CriticalCases { get; set; }
        public decimal AvgLengthOfStay { get; set; }
    }
}
