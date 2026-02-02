using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using mogaHMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace mogaHMS.Services.Specifications
{
    public class InsuranceCompanySpecification : BaseSpecification<InsuranceCompany>
    {
        // للـ list مع Pagination و Search
        public InsuranceCompanySpecification(SearchRequest request)
            : base(x => true)
        {
            // Search
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                AddCriteria(x =>
                    x.Name.Contains(request.SearchTerm) ||
                    x.Code.Contains(request.SearchTerm));
            }

            // Sorting
            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                if (request.SortDescending)
                    ApplyOrderByDescending(e => EF.Property<object>(e, request.SortBy));
                else
                    ApplyOrderBy(e => EF.Property<object>(e, request.SortBy));
            }

            // Pagination
            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

            AddIncludes();
        }

        // للـ single item حسب Id
        public InsuranceCompanySpecification(int id)
            : base(x => x.Id == id)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            AddInclude(x => x.CreatedBy);
            AddInclude(x => x.UpdatedBy);
            // لو عندك علاقات ثانية مثل Branch أو Accounts:
            // AddInclude(x => x.Branch);
            // AddInclude(x => x.Accounts);
        }
    }
}
