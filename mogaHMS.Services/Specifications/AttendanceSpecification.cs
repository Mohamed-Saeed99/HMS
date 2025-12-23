using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class AttendanceSpecification : BaseSpecification<Attendance>
    {
        public AttendanceSpecification(SearchRequest request, bool asNoTracking = true)
            : base(x => true)
        {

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

        public AttendanceSpecification(int id)
            : base(x => x.Id == id)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            AddInclude(x => x.Staff);
            AddInclude(x => x.Staff.Branch);
            AddInclude(x => x.CreatedBy);
            AddInclude(x => x.UpdatedBy);
        }
    }
}
