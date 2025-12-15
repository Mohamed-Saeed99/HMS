namespace mogaHMS.Domain.Entities;

public class Encounter : BaseEntity
{
    public string EncounterCode { get; set; } = default!;
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }

    public EncounterType Type { get; set; }
    public EncounterStatus Status { get; set; } = EncounterStatus.Open;

    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
    //public int? AppointmentId { get; set; }
    //public int? AdmissionId { get; set; }
    //public int? EmergencyVisitId { get; set; }
    public Appointment? Appointment { get; set; }
    public Admission? Admission { get; set; }
    public EmergencyVisit? EmergencyVisit { get; set; }
    public Patient Patient { get; set; } = default!;
}

public enum EncounterType
{
    Outpatient,
    Inpatient,
    Emergency,
    Diagnostic    // تحاليل او أشعة
}

public enum EncounterStatus
{
    Open,
    Closed
}