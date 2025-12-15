using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Admissions
{
    public class CreateAdmissionFromEmergencyRequest
    {
        public int EmergencyVisitId { get; set; }

        public int DepartmentId { get; set; }
        public int RoomId { get; set; }
        public int BedId { get; set; }
        public int? DoctorId { get; set; }

        public AdmissionType AdmissionType { get; set; }
        public PaymentMethodType? PaymentMethod { get; set; }

        public string? InitialDiagnosis { get; set; }
        public string? HealthStatus { get; set; }
        public string? Notes { get; set; }

        public bool HasCompanion { get; set; }
        public string? CompanionName { get; set; }
        public string? CompanionPhone { get; set; }
        public string? CompanionNationalId { get; set; }
    }

}
