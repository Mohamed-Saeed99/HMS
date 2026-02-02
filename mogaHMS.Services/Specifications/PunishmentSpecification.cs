using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class PunishmentSpecification : BaseSpecification<Punishment>
    {
        public PunishmentSpecification(SearchRequest request, bool asNoTracking = true)
            : base(x => true)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();
                AddCriteria(x =>
                    (x.DeductionReason != null && x.DeductionReason.ToLower().Contains(term)) ||
                    (x.Notes != null && x.Notes.ToLower().Contains(term)) ||
                    x.Staff.FullName.ToLower().Contains(term)
                );
            }

            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                if (request.SortDescending)
                    ApplyOrderByDescending(e => EF.Property<object>(e, request.SortBy));
                else
                    ApplyOrderBy(e => EF.Property<object>(e, request.SortBy));
            }
            else
            {
                ApplyOrderByDescending(x => x.PunishmentDate);
            }

            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

            AddIncludes();

            if (asNoTracking)
                ApplyAsNoTracking();
        }

        public PunishmentSpecification(int id)
            : base(x => x.Id == id)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            AddInclude(x => x.Staff);
            AddInclude(x => x.CreatedBy);
            AddInclude(x => x.UpdatedBy);
        }
    }
}
