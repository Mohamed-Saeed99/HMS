using mogaHMS.Domain.Entities;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class MedicalServiceRequest
    {
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public List<DayOfWeek> WeekDays { get; set; } = [];
        public MedicalServiceScope Scope { get; set; }
        public int? DepartmentId { get; set; }
    }
}
