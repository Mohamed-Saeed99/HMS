using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Specifications;

namespace mogaHMS.Services.Specifications;

public class MedicalServiceSpecification : BaseSpecification<MedicalService>
{
    public MedicalServiceSpecification(SearchRequest request)
        : base(ms => !ms.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(ms =>
                ms.Name.Contains(request.SearchTerm) ||
                ms.Type.Contains(request.SearchTerm));
        }

        ApplyOrderBy(ms => ms.Name);

        ApplyPagination(
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize
        );

        AddInclude(ms => ms.Department);

        AddInclude(ms => ms.Schedules
            .Where(s => !s.IsDeleted));
    }

    public MedicalServiceSpecification(int id)
        : base(ms => ms.Id == id && !ms.IsDeleted)
    {
        AddInclude(ms => ms.Department);

        AddInclude(ms => ms.Schedules
            .Where(s => !s.IsDeleted));

        AddInclude(ms => ms.DoctorMedicalServices
            .Where(dms => !dms.IsDeleted));
    }
}
