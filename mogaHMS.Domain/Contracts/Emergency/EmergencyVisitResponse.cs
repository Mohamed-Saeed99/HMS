using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Emergency
{
    public class EmergencyVisitResponseDto
    {
        public int Id { get; set; }
        public string EncounterCode { get; set; } = default!;
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;

        public DateTime ArrivalTime { get; set; }
        public string? ChiefComplaint { get; set; }

        public EmergencySeverity Severity { get; set; }
        public EmergencyStatus Status { get; set; }
        public string? BloodPressure { get; set; }
        public int? HeartRate { get; set; }
        public int? RespiratoryRate { get; set; }
        public float? Temperature { get; set; }
        public int? OxygenSaturation { get; set; }

        public int? PainScore { get; set; }
        public string? Allergies { get; set; }
        public DateTime? DischargeTime { get; set; }
        public string? DoctorName { get; set; }

        public bool IsAdmitted { get; set; }
        public int? AdmissionId { get; set; }

        public string? CompanionName { get; set; }
        public string? CompanionNationalId { get; set; }
        public string? CompanionPhone { get; set; }
    }
    public class EmergencySummaryResponse
    {
        public int Waiting { get; set; }
        public int UnderTriage { get; set; }
        public int UnderAssessment { get; set; }
        public int UnderTreatment { get; set; }
        public double AvgWaitMinutes { get; set; }
        public double AvgStayMinutes { get; set; }
        public int TodayTotal { get; set; }
        public int AdmittedToday { get; set; }
    }

}
