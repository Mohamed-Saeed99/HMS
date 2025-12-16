using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Appointments
{
    public class AppointmentResponse
    {
        public int Id { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string AppointmentTime { get; set; } = string.Empty;
        public int AppointmentNumber { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Reason { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhone { get; set; }

        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; } = string.Empty;
        public string MedicalServiceName { get; set; } = default!;
        public decimal? MedicalServicePrice { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? EncounterId { get; set; }

    }
}
