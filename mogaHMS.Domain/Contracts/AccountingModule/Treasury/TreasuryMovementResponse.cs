using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.Treasury
{
    public class TreasuryMovementResponse
    {
        public int Id { get; set; }
        public int TreasuryId { get; set; }
        public string TreasuryName { get; set; } = string.Empty;
        public int TreasuryNumber { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal PreviousBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public DateTime? OpenedIn { get; set; }
        public DateTime? ClosedIn { get; set; }
        public bool IsClosed { get; set; }
        public bool? IsReEnabled { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
        public decimal Balance { get; set; }
        public List<TransactionDetail> Transactions { get; set; } = new();
    }
    public class TransactionDetail
    {
        public string DocumentId { get; set; }
        public DateTime? Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ReceivedFrom { get; set; } = string.Empty;
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public int? AccountId { get; set; }
    }
}
