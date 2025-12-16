namespace mogaHMS.Services.Specifications
{
    public class AppointmentSpecification : BaseSpecification<Appointment>
    {
        public AppointmentSpecification(SearchRequest request)
            : base(a => !a.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                AddCriteria(a =>
                    a.Patient.FullName.Contains(request.SearchTerm) ||
                    (a.Patient.Phone != null && a.Patient.Phone.Contains(request.SearchTerm)) ||
                    (a.Doctor != null && a.Doctor.FullName.Contains(request.SearchTerm))
                );
            }

            ApplyOrderByDescending(a => a.AppointmentDate);
            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

            AddInclude(a => a.Patient);
            AddInclude(a => a.Doctor);
            AddInclude(a => a.Encounter);
            AddInclude(a => a.MedicalServiceDetails);
            AddInclude("MedicalServiceDetails.MedicalService");
        }

        public class AppointmentWithServicesSpecification: BaseSpecification<Appointment>
        {
            public AppointmentWithServicesSpecification(int id)
                : base(a => a.Id == id && !a.IsDeleted)
            {
                AddInclude(a => a.Patient);
                AddInclude(a => a.Doctor);
                AddInclude(a => a.MedicalServiceDetails);
                AddInclude("MedicalServiceDetails.MedicalService");
            }
        }


        public AppointmentSpecification(int id)
            : base(a => a.Id == id && !a.IsDeleted)
        {
            AddInclude(a => a.Patient);
            AddInclude(a => a.MedicalServiceDetails);
            AddInclude("MedicalServiceDetails.MedicalService");
            AddInclude(a => a.Doctor);
            AddInclude(a => a.Encounter);
        }
    }

}
