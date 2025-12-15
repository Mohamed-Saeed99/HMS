using mogaHMS.Domain.Entities;

namespace mogaHMS.Services.Specifications;

public class RoomSpecification : BaseSpecification<Room>
{
    public RoomSpecification(SearchRequest request)
        : base(r => !r.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(r =>
                r.Number.ToString().Contains(request.SearchTerm));
        }

        ApplyOrderByDescending(r => r.CreatedOn);
        ApplyPagination(
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize);

        AddInclude(r => r.Beds);
        AddInclude(r => r.Ward);
    }

    public RoomSpecification(int id)
        : base(r => r.Id == id && !r.IsDeleted)
    {
        AddInclude(r => r.Beds);
        AddInclude(r => r.Ward);
    }
}
