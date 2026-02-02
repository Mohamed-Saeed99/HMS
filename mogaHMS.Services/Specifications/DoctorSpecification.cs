namespace mogaHMS.Services.Specifications;

public class DoctorSpecification : BaseSpecification<Doctor>
{
    public DoctorSpecification(SearchRequest request)
            : base(a => !a.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(a =>
                a.FullName.Contains(request.SearchTerm) ||
                (a.Phone != null && a.Phone.Contains(request.SearchTerm)) ||
                (a.FullName != null && a.FullName.Contains(request.SearchTerm))
            );
        }

        ApplyOrderByDescending(a => a.CreatedOn);
        ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

        AddInclude(a => a.DoctorMedicalServices);
        AddInclude("DoctorMedicalServices.MedicalService");
        AddInclude(a => a.Schedules);
        AddInclude(a => a.Appointments);
        AddInclude(a => a.Admissions);
        AddInclude(a => a.Department);

    }

    public DoctorSpecification(int id)
        : base(a => a.Id == id && !a.IsDeleted)
    {
        AddInclude(a => a.DoctorMedicalServices);
        AddInclude("DoctorMedicalServices.MedicalService");
        AddInclude(a => a.Schedules);
        AddInclude(a => a.FinancialSetting);
        AddInclude(a => a.Appointments);
        AddInclude(a => a.Admissions);
        AddInclude(a => a.Department);

    }
}

