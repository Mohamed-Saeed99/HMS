using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class SupplyReceiptSpecification : BaseSpecification<SupplyReceipt>
    {
        public SupplyReceiptSpecification(SearchRequest request, bool asNoTracking = true)
        //: base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();
                AddCriteria(x =>
                    x.Treasury.Name.ToLower().Contains(term) ||
                    (x.Account.NameAR != null && x.Account.NameAR.ToLower().Contains(term) ||
                    (x.Account.NameEN != null && x.Account.NameEN.ToLower().Contains(term)))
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

        public SupplyReceiptSpecification(int id)
            : base(x => x.Id == id)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            AddInclude(x => x.Treasury);
            AddInclude(x => x.Account);
            AddInclude(x => x.CostCenter);
            AddInclude(x => x.DailyRestriction);
            AddInclude(x => x.Invoice);
        }
    }
}
