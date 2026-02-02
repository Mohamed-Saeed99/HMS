namespace mogaHMS.Domain.Entities;

public class MedicalService : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal? Price { get; set; } = 0M;

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public ICollection<DoctorMedicalService> DoctorMedicalServices { get; set; } = new HashSet<DoctorMedicalService>();
    public ICollection<MedicalServiceSchedule> Schedules { get; set; } = new HashSet<MedicalServiceSchedule>();
    public MedicalServiceScope Scope { get; set; }
}

public enum MedicalServiceScope
{
    Outpatient,
    Emergency,
    Inpatient,
    Surgery,
    Lab,
    Radiology
}



public class MedicalServiceSchedule : BaseEntity
{
    public DayOfWeek WeekDay { get; set; }

    public int MedicalServiceId { get; set; }
    public MedicalService MedicalService { get; set; } = default!;
}

public class MedicalServiceDetail : BaseEntity
{
    public int MedicalServiceId { get; set; }
    public MedicalService MedicalService { get; set; } = default!;

    public int? EncounterId { get; set; }
    public Encounter? Encounter { get; set; }

    public int? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    public int? AdmissionId { get; set; }
    public Admission? Admission { get; set; }

    public int? EmergencyVisitId { get; set; }
    public EmergencyVisit? EmergencyVisit { get; set; }

    public int? LabOrderId { get; set; }
    public LabOrder? LabOrder { get; set; }

    public int? RadiologyOrderId { get; set; }
    public RadiologyOrder? RadiologyOrder { get; set; }

    public int? InsuranceCompanyId { get; set; }
    public InsuranceCompany? InsuranceCompany { get; set; }

    public int? InsurancePlanId { get; set; }
    public InsurancePlan? InsurancePlan { get; set; }

    public int? InsuranceCategoryId { get; set; }
    public InsuranceCategory? InsuranceCategory { get; set; }
    public decimal TotalPrice { get; set; }

    public decimal InsuranceAmount { get; set; }
    public decimal PatientAmount { get; set; }

    public DateTime ServiceDate { get; set; } = DateTime.UtcNow;
}
