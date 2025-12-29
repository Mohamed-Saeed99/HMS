using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class EmergencyVisit : BaseEntity
{
    public int PatientId { get; set; }
    public DateTime ArrivalTime { get; set; } = DateTime.UtcNow;
    public int? EncounterId { get; set; }
    public Encounter? Encounter { get; set; }
    public EmergencySeverity Severity { get; set; }
    public EmergencyStatus Status { get; set; } = EmergencyStatus.Waiting;
    public string? ChiefComplaint { get; set; }

    public string? BloodPressure { get; set; } // ضغط الدم
    public int? HeartRate { get; set; } // معدل ضربات القلب
    public int? RespiratoryRate { get; set; } // معدل التنفس
    public float? Temperature { get; set; } // درجة الحرارة
    public int? OxygenSaturation { get; set; } // تشبع الأكسجين
    public int? PainScore { get; set; }
    public string? Allergies { get; set; } // حساسية
    public string? AssessmentNotes { get; set; } // التشخيص
    public string? TreatmentNotes { get; set; }  // العلاج

    public string? CompanionName { get; set; } = string.Empty;
    public string? CompanionPhone { get; set; } = string.Empty;
    public string? CompanionNationalId { get; set; } = string.Empty;
    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public int? AdmissionId { get; set; }
    public Admission? Admission { get; set; }

    public DateTime? DischargeTime { get; set; }
    public string? DischargeNotes { get; set; }
    public DateTime? LastStatusUpdate { get; set; }

    public Patient Patient { get; set; } = default!;
    public int? ShiftId { get; set; }
    public Shift? Shift { get; set; } = default!;
    public bool IsMedicalClosed { get; set; } = false;
    public bool IsFinancialClosed { get; set; } = false;
    public int? MedicalServiceId { get; set; }
    public MedicalService? MedicalService { get; set; } = default!;

    public ICollection<MedicalServiceDetail> MedicalServiceDetails { get; set; }
        = new HashSet<MedicalServiceDetail>();
}
