using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class MedicalService : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal? Price { get; set; } = 0M;
    public string Type { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public ICollection<DoctorMedicalService> DoctorMedicalServices { get; set; } = new HashSet<DoctorMedicalService>();
    public ICollection<MedicalServiceSchedule> Schedules { get; set; } = new HashSet<MedicalServiceSchedule>();
}

public class MedicalServiceSchedule : BaseEntity
{
    public DayOfWeek WeekDay { get; set; }

    public int MedicalServiceId { get; set; }
    public MedicalService MedicalService { get; set; } = default!;
}

public class MedicalServiceDetail : BaseEntity
{
    public int AppointmentId { get; set; }
    public int MedicalServiceId { get; set; }
    public int? RadiologyBodyTypeId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public Appointment Appointment { get; set; }
    public MedicalService? MedicalService { get; set; }
}