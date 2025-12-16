using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings;

public class MedicalServiceResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public MedicalServiceScope Scope { get; set; }
    public int? DepartmentId { get; set; }
    public string DepartmentName { get; set; }

    public List<MedicalServiceScheduleResponse> MedicalServiceSchedules { get; set; } = [];
}
public class MedicalServiceScheduleResponse
{
    public int Id { get; set; }
    public DayOfWeek WeekDay { get; set; }
}
