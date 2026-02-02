using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction
{
    public class AccountReportResponse
    {
        public int DailyRestrictionId { get; set; }
        public string? DailyRestrictionNumber { get; set; }
        public DateTime? DailyRestrictionDate { get; set; }
        public int? AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? Description { get; set; }
        public decimal? Debits { get; set; }
        public decimal? Credits { get; set; }
        public decimal? Balance { get; set; }

        public string? From { get; set; }
        public string? To { get; set; }
    }
}
