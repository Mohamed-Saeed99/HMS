using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.Treasury
{
    public class TreasuryTransactionResponse
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int TreasuryId { get; set; }
        public decimal PreviousBalance { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
        public decimal CurrentBalance { get; set; }
        public List<TransactionDetail> Transactions { get; set; } = new();
    }
}
