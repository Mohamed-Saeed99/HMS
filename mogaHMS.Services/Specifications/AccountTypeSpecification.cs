using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class AccountTypeSpecification : BaseSpecification<AccountType>
    {
        public AccountTypeSpecification(SearchRequest request, bool asNoTracking = true)
            : base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();

                AddCriteria(x =>
                    (x.NameAR != null && x.NameAR.Contains(term)) ||
                    (x.NameEN != null && x.NameEN.Contains(term))
                );
            }

            ApplyOrderBy(x => x.NameAR);

            if (asNoTracking)
                ApplyAsNoTracking();

            AddIncludes();
        }

        public AccountTypeSpecification(int id)
            : base(x => x.Id == id && !x.IsDeleted)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            Includes.Add(x => x.Accounts);
        }
    }
}
