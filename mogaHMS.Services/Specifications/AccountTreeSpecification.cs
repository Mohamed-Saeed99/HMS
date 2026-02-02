using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class AccountTreeSpecification : BaseSpecification<AccountTree>
    {
        public AccountTreeSpecification(SearchRequest request, bool asNoTracking = true)
            : base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();

                AddCriteria(x =>
                    (x.AccountNumber != null && x.AccountNumber.Contains(term)) ||
                    (x.NameAR != null && x.NameAR.Contains(term)) ||
                    (x.NameEN != null && x.NameEN.Contains(term))
                );
            }
            ApplyOrderBy(x => x.AccountNumber);
            if (asNoTracking)
                ApplyAsNoTracking();
            AddIncludes();
        }

        public AccountTreeSpecification(int id)
            : base(x => x.Id == id && !x.IsDeleted)
        {
            AddIncludes();
        }

        public AccountTreeSpecification(string? searchText, bool asNoTracking = true)
            : base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();
                AddCriteria(a =>
                    a.NameAR.Contains(searchText) ||
                    (a.NameEN != null && a.NameEN.Contains(searchText)) ||
                    a.AccountNumber.Contains(searchText));
            }

            if (asNoTracking)
                ApplyAsNoTracking();

            AddIncludes();
        }

        private void AddIncludes()
        {
            Includes.Add(x => x.ParentAccount);
            //Includes.Add(x => x.Children);
            //Includes.Add(x => x.AccountType);
            Includes.Add(x => x.CostCenterTree);
            //AddInclude("ParentAccount.ParentAccount");
            //AddInclude("ParentAccount.ParentAccount.ParentAccount");
            //AddInclude("ParentAccount.ParentAccount.ParentAccount.ParentAccount");
            //AddInclude("Children.ParentAccount");
        }
    }
}
