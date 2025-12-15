namespace mogaHMS.Services.Specifications;

public class BedSpecification : BaseSpecification<Bed>
{
    public BedSpecification(SearchRequest request)
        : base(b => !b.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(b =>
                b.Number.ToString().Contains(request.SearchTerm));
        }

        ApplyOrderByDescending(b => b.CreatedOn);
        ApplyPagination(
            (request.PageNumber - 1) * request.PageSize,
            request.PageSize);

        AddInclude(b => b.Room);
    }

    public BedSpecification(int id)
        : base(b => b.Id == id && !b.IsDeleted)
    {
        AddInclude(b => b.Room);
    }

    public BedSpecification(int roomId, bool byRoom)
        : base(b => b.RoomId == roomId && !b.IsDeleted)
    {
        ApplyOrderByDescending(b => b.CreatedOn);
    }
}
