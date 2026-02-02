namespace mogaHMS.Domain.Entities;

public class Patient : BaseEntity
{
    required
    public string FullName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? NationalId { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string Nation { get; set; } = "مصر";

    public string? EmergencyPhone01 { get; set; }
    public string? EmergencyContact01 { get; set; }

    public string? EmergencyPhone02 { get; set; }
    public string? EmergencyContact02 { get; set; }

    public string? Notes { get; set; }
    public Gender? Gender { get; set; }
    public PatientStatus? Status { get; set; }



    public int? InsuranceCompanyId { get; set; }
    public int? InsuranceCategoryId { get; set; }
    public string? InsuranceNumber { get; set; }

    public InsuranceCompany? InsuranceCompany { get; set; }
    public InsuranceCategory? InsuranceCategory { get; set; }

    public ICollection<PatientAttachment> Attachments { get; set; } = new HashSet<PatientAttachment>();
    public ICollection<PatientMedicalHistory> MedicalHistories { get; set; } = new HashSet<PatientMedicalHistory>();
    public ICollection<Admission> Admissions { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
    public ICollection<EmergencyVisit> EmergencyVisits { get; set; }

    public ICollection<LabOrder> LabOrders { get; set; }
    public ICollection<RadiologyOrder> RadiologyOrders { get; set; }

    public ICollection<Encounter> Encounters { get; set; } = new HashSet<Encounter>();
    public DateTime? LastVisitDate { get; set; }
}
