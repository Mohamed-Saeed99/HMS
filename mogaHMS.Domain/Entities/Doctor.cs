namespace mogaHMS.Domain.Entities;

public class Doctor : BaseEntity
{
    public int? AccountId { get; set; }
    public string? NationalId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public StaffStatus Status { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public string? Degree { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int? DepartmentId { get; set; }
    public DateOnly StartDate { get; set; }
    public string? Notes { get; set; }
    public string? PhotoUrl { get; set; }
    public Department? Department { get; set; } = null!;
    public AccountTree? AccountTree { get; set; }
    public DoctorFinancialSetting? FinancialSetting { get; set; }
    public ICollection<DoctorMedicalService> DoctorMedicalServices { get; set; } = new List<DoctorMedicalService>();
    public ICollection<DoctorRating>? Ratings { get; set; } = new HashSet<DoctorRating>();
    public ICollection<DoctorSchedule> Schedules { get; set; } = new HashSet<DoctorSchedule>();
    public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    public ICollection<Admission> Admissions { get; set; } = new HashSet<Admission>();
}
public class DoctorRating : BaseEntity
{
    public int DoctorId { get; set; }
    public DateTime Date { get; set; }
    public decimal Rating { get; set; }
    public string Comments { get; set; } = string.Empty;
    public Doctor Doctor { get; set; } = default!;
}

public class DoctorSchedule : BaseEntity
{
    public int DoctorId { get; set; }
    public string WeekDay { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public int Capacity { get; set; } = 0;
    public int CurrentAppointments { get; set; } = 0;

    public Doctor Doctor { get; set; } = default!;
}

public class DoctorFinancialSetting : BaseEntity
{
    public int DoctorId { get; set; }

    public decimal Percentage { get; set; }

    public Doctor Doctor { get; set; } = default!;
}
public class DoctorFinancialTransaction : BaseEntity
{
    public int DoctorId { get; set; }
    public DateTime Date { get; set; }

    public DoctorTransactionType Type { get; set; }
    public decimal Amount { get; set; }

    public int? ReferenceId { get; set; } 
    public string? Notes { get; set; }

    public Doctor Doctor { get; set; } = default!;
}

public enum DoctorTransactionType
{
    ServiceRevenue,  
    MaterialExpense,
}

public class DoctorMonthlyStatement : BaseEntity
{
    public int DoctorId { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }

    public decimal GrossAmount { get; set; }   // إجمالي الخدمات
    public decimal Expenses { get; set; }       // المستهلكات
    public decimal NetAmount { get; set; }      // بعد الخصم

    public decimal DoctorShare { get; set; }
    public decimal HospitalShare { get; set; }

    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }

    public Doctor Doctor { get; set; } = default!;
}
