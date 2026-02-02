using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction
{
    public class PartialDailyRestrictionResponse
    {
        public int? Id { get; set; }
        public string? RestrictionNumber { get; set; }
        public DateTime? RestrictionDate { get; set; }
        public string? AccountingGuidanceName { get; set; }
        public string? From { get; set; }
        public string? To { get; set; }
        public decimal Amount { get; set; }
        public string? Number { get; set; }
        public List<DailyRestrictionDetailResponse> Details { get; set; } = [];

    }
}
