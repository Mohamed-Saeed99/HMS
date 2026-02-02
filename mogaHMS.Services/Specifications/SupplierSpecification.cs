using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class SupplierSpecification : BaseSpecification<Supplier>
    {
        public SupplierSpecification(SearchRequest request) :
            base(i => true)

        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                AddCriteria(i => i.Name.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                if (request.SortDescending)
                    ApplyOrderByDescending(e => EF.Property<object>(e, request.SortBy));
                else
                    ApplyOrderBy(e => EF.Property<object>(e, request.SortBy));
            }

            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);


            AddIncludes();
        }

        public SupplierSpecification(int id)
            : base(i => i.Id == id)
        {
            AddIncludes();
        }



        private void AddIncludes()
        {
            AddInclude(i => i.CreatedBy);
            AddInclude(i => i.UpdatedBy);
        }
    }

}
