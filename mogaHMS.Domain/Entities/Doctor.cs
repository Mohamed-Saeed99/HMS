using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class Doctor : BaseEntity
{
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
    public double? Price { get; set; }
    public int? DepartmentId { get; set; }
    public DateOnly StartDate { get; set; }
    public string? Notes { get; set; }
    public string? PhotoUrl { get; set; }
    public Department? Department { get; set; } = null!;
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