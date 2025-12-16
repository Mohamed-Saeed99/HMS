using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications;

public class AdmissionSpecification : BaseSpecification<Admission>
{
    public AdmissionSpecification(SearchRequest request)
        : base(a => !a.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(a =>
                a.Patient.FullName.Contains(request.SearchTerm) ||
                (a.Patient.Phone != null && a.Patient.Phone.Contains(request.SearchTerm))
            );
        }

        ApplyOrderByDescending(a => a.AdmissionDate);
        ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

        AddIncludes();
    }

    public AdmissionSpecification(int id)
        : base(a => a.Id == id && !a.IsDeleted)
    {
        AddIncludes();
    }

    private void AddIncludes()
    {
        AddInclude(a => a.Patient);
        AddInclude(a => a.Doctor);
        AddInclude(a => a.Department);
        AddInclude(a => a.Room);
        AddInclude(a => a.Bed);
        AddInclude(a => a.Encounter);
        AddInclude(a => a.Charges);
        AddInclude("Charges.MedicalService");
        AddInclude("Charges.Doctor");
    }
}

public class AdmissionByIdSpecification : BaseSpecification<Admission>
{
    public AdmissionByIdSpecification(int admissionId)
        : base(a => a.Id == admissionId && !a.IsDeleted)
    {
        AddInclude(a => a.Patient);
        AddInclude(a => a.Doctor);
        AddInclude(a => a.Department);
        AddInclude(a => a.Room);
        AddInclude(a => a.Bed);
        AddInclude(a => a.Encounter);
        AddInclude(a => a.Charges);
        AddInclude("Charges.MedicalService");
        AddInclude("Charges.Doctor");
    }
}
