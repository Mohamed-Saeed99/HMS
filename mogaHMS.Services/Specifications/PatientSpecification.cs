using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications;

public class PatientSpecification : BaseSpecification<Patient>
{
    public PatientSpecification(SearchRequest request)
        : base(p => !p.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(p =>
                p.FullName.Contains(request.SearchTerm) ||
                (p.Phone != null && p.Phone.Contains(request.SearchTerm)) ||
                (p.NationalId != null && p.NationalId.Contains(request.SearchTerm))
            );
        }


        if (!string.IsNullOrWhiteSpace(request.SortBy))
        {
            if (request.SortDescending)
                ApplyOrderByDescending(p => EF.Property<object>(p, request.SortBy));
            else
                ApplyOrderBy(p => EF.Property<object>(p, request.SortBy));
        }
        else
        {
            ApplyOrderByDescending(p => p.CreatedOn);
        }

        ApplyPagination(
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize
        );

        AddIncludes();
    }

    public PatientSpecification(int id)
        : base(p => p.Id == id && !p.IsDeleted)
    {
        AddIncludes();
    }

    private void AddIncludes()
    {
        AddInclude(p => p.InsuranceCompany);
        AddInclude(p => p.InsuranceCategory);
        AddInclude(p => p.CreatedBy);
        AddInclude(p => p.UpdatedBy);
    }
}

public class PatientMedicalTimelineSpecification : BaseSpecification<Patient>
{
    public PatientMedicalTimelineSpecification(int patientId)
        : base(p => p.Id == patientId && !p.IsDeleted)
    {
        AddInclude(p => p.Admissions);
        AddInclude("Admissions.Room");
        AddInclude("Admissions.Bed");
        AddInclude("Admissions.Doctor");
        AddInclude("Admissions.Department");

        AddInclude(p => p.Appointments);
        AddInclude("Appointments.Doctor");
        AddInclude("Appointments.MedicalServiceDetails.MedicalService");

        AddInclude(p => p.LabOrders);
        AddInclude("LabOrders.Results.Attachments");
        AddInclude("LabOrders.MedicalServiceDetails.MedicalService");

        AddInclude(p => p.RadiologyOrders);
        AddInclude("RadiologyOrders.Results.Attachments");
        AddInclude("RadiologyOrders.MedicalServiceDetails.MedicalService");
    }
}
