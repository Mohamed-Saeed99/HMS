using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class CostCenterTreeSpecification : BaseSpecification<CostCenterTree>
    {
        public CostCenterTreeSpecification(SearchRequest request, bool asNoTracking = true)
            : base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();

                AddCriteria(x =>
                    (x.CostCenterNumber != null && x.CostCenterNumber.Contains(term)) ||
                    (x.NameAR != null && x.NameAR.Contains(term)) ||
                    (x.NameEN != null && x.NameEN.Contains(term))
                );
            }

            ApplyOrderBy(x => x.CostCenterNumber);

            if (asNoTracking)
                ApplyAsNoTracking();

            AddIncludes();
        }

        public CostCenterTreeSpecification(int id)
            : base(x => x.Id == id && !x.IsDeleted)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            Includes.Add(x => x.ParentCostCenter);
            Includes.Add(x => x.Children);
            Includes.Add(x => x.LinkedAccounts);
        }
    }
}
