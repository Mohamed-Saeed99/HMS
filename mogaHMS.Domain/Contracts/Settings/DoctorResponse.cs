using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class DoctorsResponse
    {
        public int Id { get; set; }
        public string? NationalId { get; set; }
        public string FullName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public int? DepartmentId { get; set; }
        public DateOnly StartDate { get; set; }
        public string? PhotoUrl { get; set; }

        public string DepartmentName { get; set; }
        public decimal? Percentage { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; }
        public string MaritalStatus { get; set; }
        public string? Degree { get; set; }

        //public int? MedicalServiceId { get; set; }
        //public string? MedicalServiceName { get; set; }
        public List<DoctorScheduleResponse> DoctorSchedules { get; set; } = [];
        public List<DoctorMedicalServiceResponse> DoctorMedicalServices { get; set; } = [];

        // Audit properties
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public bool? IsDeleted { get; set; }

    }
    public class DoctorMedicalServiceResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal? Price { get; set; }
    }
    public class DoctorScheduleResponse
    {
        public int Id { get; set; }
        public string WeekDay { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
    }

    public class DoctorFinancialSummaryResponse
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int TotalServicesCount { get; set; }

        public decimal GrossRevenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal NetRevenue { get; set; }

        public decimal DoctorPercentage { get; set; }
        public decimal DoctorShare { get; set; }
        public decimal HospitalShare { get; set; }
    }

}
