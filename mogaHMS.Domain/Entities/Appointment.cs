namespace mogaHMS.Domain.Entities;

public class Appointment : BaseEntity
{
    public int? EncounterId { get; set; }
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public bool IsInsurance { get; set; }
    public int? PatientInsuranceId { get; set; }

    public DateTime? AppointmentDate { get; set; }
    public int DurationInMinutes { get; set; } = 15;

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public AppointmentType? Type { get; set; }

    public PaymentMethodType? PaymentMethod { get; set; }
    public BillingStatus BillingStatus { get; set; } = BillingStatus.Unpaid;

    public int AppointmentNumber { get; set; }
    public string? CancellationReason { get; set; }

    public DateTime? CheckInTime { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public int? RoomId { get; set; }
    public int? ShiftId { get; set; }

    public bool IsClosed { get; set; } = false;
    public Encounter? Encounter { get; set; }
    public Patient Patient { get; set; } = default!;
    public Doctor? Doctor { get; set; }
    public Shift Shift { get; set; } = default!;

    public ICollection<MedicalServiceDetail> MedicalServiceDetails { get; set; } = new HashSet<MedicalServiceDetail>();

    public Invoice? Invoice { get; set; }
}