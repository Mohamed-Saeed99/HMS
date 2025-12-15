using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class DoctorRequest
    {
        public string? NationalId { get; set; }
        public string FullName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        //public int? SpecialtyId { get; set; } = null;
        public int? DepartmentId { get; set; } = null;
        public DateOnly StartDate { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; }
        public string MaritalStatus { get; set; }
        public string? Degree { get; set; }
        public double? Price { get; set; }
        public IFormFile? Photo { get; set; }
        //public bool IsActive { get; set; }

        //public List<int> MedicalServiceIds { get; set; } = []; 
        public List<DoctorScheduleRequest>? DoctorSchedules { get; set; } = [];
    }
    public class DoctorScheduleRequest
    {
        public string WeekDay { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
        public bool IsWorking { get; set; }
    }
}
