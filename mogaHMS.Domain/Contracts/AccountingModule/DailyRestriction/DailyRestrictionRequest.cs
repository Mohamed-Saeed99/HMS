using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction
{
    public class DailyRestrictionRequest
    {
        public DateTime RestrictionDate { get; set; }
        public string RestrictionType { get; set; }
        //public string? LedgerNumber { get; set; }
        public string? Description { get; set; }
        public string AccountingGuidance { get; set; }
        public List<DailyRestrictionDetailRequest> Details { get; set; } = new();
    }

    public class DailyRestrictionDetailRequest
    {
        public int AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public int? CostCenterId { get; set; }
        public string? Note { get; set; }
    }
}
