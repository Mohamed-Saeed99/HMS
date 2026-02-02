using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.DebitNotice
{
    public class DebitNoticeResponse : BaseEntity
    {
        public string DebitNoticeNumber { get; set; }
        public DateTime? Date { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public string? CheckNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
        public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();
    }
}
