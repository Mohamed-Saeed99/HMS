using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class RadiologyOrderSpecification : BaseSpecification<RadiologyOrder>
    {
        public RadiologyOrderSpecification(int id)
            : base(x => x.Id == id && !x.IsDeleted)
        {
            AddIncludes();
        }

        public RadiologyOrderSpecification(SearchRequest request): base(a => !a.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                AddCriteria(a =>
                    a.Patient.FullName.Contains(request.SearchTerm) ||
                    (a.Patient.Phone != null && a.Patient.Phone.Contains(request.SearchTerm))
                );
            }

            ApplyOrderByDescending(a => a.AppointmentDate);
            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

            AddIncludes();
            ApplyOrderByDescending(x => x.CreatedOn);
        }

        public class RadiologyOrderWithServicesSpecification: BaseSpecification<RadiologyOrder>
        {
            public RadiologyOrderWithServicesSpecification(int orderId)
                : base(o => o.Id == orderId)
            {
                AddInclude(o => o.Patient);
                AddInclude(o => o.MedicalServiceDetails);
                AddInclude("MedicalServiceDetails.MedicalService");
            }
        }

        private void AddIncludes()
        {
            AddInclude(x => x.Encounter);
            AddInclude(x => x.Patient);
            AddInclude(x => x.AssignedTechnician);

            AddInclude(x => x.MedicalServiceDetails);
            AddInclude("MedicalServiceDetails.MedicalService");

            AddInclude(x => x.Results);
            AddInclude("Results.Attachments");
            AddInclude("Results.MedicalServiceDetail.MedicalService");
        }
    }

}
