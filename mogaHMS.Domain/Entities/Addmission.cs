namespace mogaHMS.Domain.Entities;

public class Admission : BaseEntity
{
    public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;
    public DateTime? DischargeDate { get; set; }

    public AdmissionStatus Status { get; set; } = AdmissionStatus.Admitted;
    public AdmissionType AdmissionType { get; set; }

    public string? InitialDiagnosis { get; set; }
    public string? HealthStatus { get; set; }
    public string? Notes { get; set; }

    public bool HasCompanion { get; set; }
    public string? CompanionName { get; set; }
    public string? CompanionPhone { get; set; }
    public string? CompanionNationalId { get; set; }

    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public int DepartmentId { get; set; }
    public int RoomId { get; set; }
    public int BedId { get; set; }
    public PaymentMethodType? PaymentMethod { get; set; }

    public string? DischargeSummary { get; set; }
    public int? EncounterId { get; set; }
    public Encounter? Encounter { get; set; }

    public Patient Patient { get; set; } = default!;
    public Doctor Doctor { get; set; } = default!;
    public Department Department { get; set; } = default!;
    public Room Room { get; set; } = default!;
    public Bed Bed { get; set; } = default!;
    public MedicalService? MedicalService { get; set; }

    public ICollection<AdmissionCharge> Charges { get; set; } = new HashSet<AdmissionCharge>();
}

public class AdmissionCharge : BaseEntity
{
    public int AdmissionId { get; set; }
    public Admission Admission { get; set; } = default!;

    public int? MedicalServiceId { get; set; }
    public MedicalService? MedicalService { get; set; }

    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
}