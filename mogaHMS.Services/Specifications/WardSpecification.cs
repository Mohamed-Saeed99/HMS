namespace mogaHMS.Services.Specifications;

public class WardSpecification : BaseSpecification<Ward>
{
    public WardSpecification(SearchRequest request)
        : base(w => !w.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(w =>
                w.Name.Contains(request.SearchTerm)
            );
        }

        ApplyOrderByDescending(w => w.CreatedOn);
        ApplyPagination(
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize
        );

        AddInclude(w => w.Rooms);
    }

    public WardSpecification(int id)
        : base(w => w.Id == id && !w.IsDeleted)
    {
        AddInclude(w => w.Rooms);
    }
}
