using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Specifications;

namespace mogaHMS.Services.Specifications;

public class DepartmentSpecification : BaseSpecification<Department>
{
    public DepartmentSpecification(SearchRequest request)
        : base(d => !d.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(d =>
                d.Name.Contains(request.SearchTerm));
        }

        ApplyOrderBy(d => d.Name);

        ApplyPagination(
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize
        );
    }

    public DepartmentSpecification(int id)
        : base(d => d.Id == id && !d.IsDeleted)
    {
    }
}
