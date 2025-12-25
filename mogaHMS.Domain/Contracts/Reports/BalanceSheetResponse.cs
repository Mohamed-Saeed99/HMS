using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class BalanceSheetResponse
    {
        public BalanceSheetSection Assets { get; set; } = new BalanceSheetSection();
        public BalanceSheetSection Liabilities { get; set; } = new BalanceSheetSection();
        public BalanceSheetSection Equity { get; set; } = new BalanceSheetSection();
        public decimal TotalAssets { get; set; }
        public decimal TotalLiabilitiesAndEquity { get; set; }
        public bool IsBalanced { get; set; }
        public decimal BalanceMatchRatio { get; set; }
    }

    public class BalanceSheetSection
    {
        public string SectionName { get; set; }
        public List<BalanceSheetAccountResponse> Accounts { get; set; } = new List<BalanceSheetAccountResponse>();
        public decimal TotalBalance { get; set; }
    }

    public class BalanceSheetAccountResponse
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
    }
}
