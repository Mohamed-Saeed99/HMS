using System.Runtime.Serialization;

namespace mogaHMS.Domain.Entities;

public class RadiologyOrder : BaseEntity
{
    public int? EncounterId { get; set; }
    public int PatientId { get; set; }

    public int? AssignedTechnicianId { get; set; }
    public DateTime? AppointmentDate { get; set; }

    public RadiologyStatus Status { get; set; } = RadiologyStatus.Pending;

    public PaymentMethodType? PaymentMethod { get; set; } = PaymentMethodType.Cash;
    public BillingStatus BillingStatus { get; set; } = BillingStatus.Unpaid;

    public int AppointmentRadiologyNumber { get; set; }
    public string? CancellationReason { get; set; }

    public DateTime? CheckInTime { get; set; }
    public DateTime? EndTime { get; set; }

    public Encounter? Encounter { get; set; }
    public Patient Patient { get; set; } = default!;
    public Doctor? AssignedTechnician { get; set; }

    public ICollection<MedicalServiceDetail> MedicalServiceDetails { get; set; }
        = new HashSet<MedicalServiceDetail>();

    public ICollection<RadiologyResult> Results { get; set; }
        = new HashSet<RadiologyResult>();

    public Invoice? Invoice { get; set; }
    public int? ShiftId { get; set; }
    public Shift? Shift { get; set; } = default!;
    public bool IsMedicalClosed { get; set; } = false;
    public bool IsFinancialClosed { get; set; } = false;
}

public class RadiologyResult : BaseEntity
{
    public int RadiologyOrderId { get; set; }
    public RadiologyOrder RadiologyOrder { get; set; } = default!;

    public int MedicalServiceDetailId { get; set; }
    public MedicalServiceDetail MedicalServiceDetail { get; set; } = default!;

    public string? Diagnosis { get; set; }
    public bool? IsAbnormal { get; set; }
    public string? Recommendations { get; set; }

    public DateTime ResultDate { get; set; } = DateTime.UtcNow;
    public int? PerformedById { get; set; }
    public Doctor? PerformedBy { get; set; }

    public ICollection<RadiologyResultAttachment> Attachments { get; set; }
        = new HashSet<RadiologyResultAttachment>();
}

public class RadiologyResultAttachment : BaseEntity
{
    public int RadiologyResultId { get; set; }
    public RadiologyResult RadiologyResult { get; set; } = default!;

    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}



public enum RadiologyStatus
{
    [EnumMember(Value = "قيد الانتظار")]
    Pending,

    [EnumMember(Value = "داخل قسم الأشعة")]
    CheckedIn,

    [EnumMember(Value = "جاري الفحص")]
    InProgress,

    [EnumMember(Value = "ملغي")]
    Cancelled,

    [EnumMember(Value = "مكتمل")]
    Completed
}
