using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Appointments
{
    public class CreateAppointmentRequest
    {
        public string PatientName { get; set; } = default!;
        public string? PatientPhone { get; set; }
        public Gender Gender { get; set; }

        public AppointmentType AppointmentType { get; set; }

        public int? DoctorId { get; set; }

        public PaymentMethodType? PaymentMethod { get; set; }

        public List<int> MedicalServiceIds { get; set; } = new();
        public int? InsuranceCompanyId { get; set; }
        public int? InsuranceCategoryId { get; set; }
        public string? InsuranceNumber { get; set; }

        public string? ChiefComplaint { get; set; }
        public string? Notes { get; set; }
    }

    public class MedicalServiceModel
    {
        public DateTime AppointmentDate { get; set; }
        public List<int> MedicalServiceIds { get; set; }
        public string AppointmentType { get; set; }
    }
}
