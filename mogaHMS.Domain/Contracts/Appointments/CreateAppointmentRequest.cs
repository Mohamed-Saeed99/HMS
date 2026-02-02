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
        public DateTime AppointmentDate { get; set; }

        public int? DoctorId { get; set; }

        public PaymentMethodType? PaymentMethod { get; set; }

        public List<int> MedicalServiceIds { get; set; } = new();
        public bool IsInsurance { get; set; }

        public int? InsuranceCompanyId { get; set; }
        public int? InsurancePlanId { get; set; }
        public int? InsuranceCategoryId { get; set; }
        public string? InsuranceNumber { get; set; }

        public string? ChiefComplaint { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateAppointmentRequest
    {

        public string PatientName { get; set; } = null!;
        public string PatientPhone { get; set; } = null!;
        public Gender Gender { get; set; }

        public int? InsuranceCompanyId { get; set; }
        public int? InsuranceCategoryId { get; set; }
        public string? InsuranceNumber { get; set; }

        public DateTime AppointmentDate { get; set; }
        public int DoctorId { get; set; }
        public AppointmentType AppointmentType { get; set; }
        public PaymentMethodType PaymentMethod { get; set; }

        public List<int> MedicalServiceIds { get; set; } = new();
    }

}
