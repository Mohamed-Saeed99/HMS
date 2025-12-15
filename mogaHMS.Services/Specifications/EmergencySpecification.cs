using mogaHMS.Domain.Entities;

namespace mogaHMS.Services.Specifications;

public class EmergencySpecification : BaseSpecification<EmergencyVisit>
{
    public EmergencySpecification(SearchRequest request)
        : base(e => !e.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(e =>
                e.Patient.FullName.Contains(request.SearchTerm) ||
                (e.Patient.Phone != null && e.Patient.Phone.Contains(request.SearchTerm)) ||
                (e.Encounter != null && e.Encounter.EncounterCode.Contains(request.SearchTerm))
            );
        }

        ApplyOrderByDescending(e => e.ArrivalTime);
        ApplyPagination(
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize);

        AddIncludes();
    }

    private void AddIncludes()
    {
        AddInclude(e => e.Patient);
        AddInclude(e => e.Doctor);
        AddInclude(e => e.Encounter);
        AddInclude(e => e.Admission);
    }
}

public class EmergencyByIdSpecification : BaseSpecification<EmergencyVisit>
{
    public EmergencyByIdSpecification(int id)
        : base(e => e.Id == id && !e.IsDeleted)
    {
        AddInclude(e => e.Patient);
        AddInclude(e => e.Doctor);
        AddInclude(e => e.Encounter);
        AddInclude(e => e.Admission);
    }
}

public class EmergencyActiveSpecification : BaseSpecification<EmergencyVisit>
{
    public EmergencyActiveSpecification()
        : base(e =>
            !e.IsDeleted &&
            e.Status != EmergencyStatus.Discharged &&
            e.Status != EmergencyStatus.Admitted &&
            e.Status != EmergencyStatus.Transferred)
    {
        AddInclude(e => e.Patient);
        AddInclude(e => e.Doctor);
        AddInclude(e => e.Encounter);

        ApplyOrderByDescending(e => e.ArrivalTime);
    }
}