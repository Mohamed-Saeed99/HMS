using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class DispensePermissionSpecification : BaseSpecification<DispensePermission>
    {
        public DispensePermissionSpecification(SearchRequest request, bool asNoTracking = true)
        //: base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();

                AddCriteria(x =>
                    (x.DispenseTo != null && x.DispenseTo.Contains(term)) ||
                    (x.Notes != null && x.Notes.Contains(term)) ||
                    (x.Treasury != null && x.Treasury.Name.Contains(term))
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
                ApplyOrderByDescending(x => x.Id);
            }

            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

            AddIncludes();

            if (asNoTracking)
                ApplyAsNoTracking();
        }

        public DispensePermissionSpecification(int id)
            : base(x => x.Id == id)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            Includes.Add(x => x.Treasury);
            Includes.Add(x => x.CostCenter);
            Includes.Add(x => x.Account);
            Includes.Add(x => x.CreatedBy);
            Includes.Add(x => x.UpdatedBy);
            Includes.Add(x => x.DailyRestriction);
        }
    }
}
