using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public sealed class InsuranceCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Rate { get; set; } = 0m;

        public int InsuranceCompanyId { get; set; }
        public InsuranceCompany InsuranceCompany { get; set; } = default!;
    }
}
