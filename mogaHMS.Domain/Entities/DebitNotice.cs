using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class DebitNotice : BaseEntity
    {
        public string DebitNoticeNumber { get; set; }
        public DateTime? Date { get; set; }
        public string? CheckNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Notes { get; set; }


        public int AccountId { get; set; }
        public int BankId { get; set; }
        public int? DailyRestrictionId { get; set; }

        public Bank Bank { get; set; } = default!;
        public AccountTree Account { get; set; } = default!;
        public DailyRestriction? DailyRestriction { get; set; } = default!;
    }
}
