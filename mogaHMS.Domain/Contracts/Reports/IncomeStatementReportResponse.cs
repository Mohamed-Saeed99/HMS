using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class IncomeStatementReportResponse
    {
        public List<IncomeStatementGroup> Groups { get; set; } = new();
        public decimal? TotalRevenue { get; set; }
        public decimal? TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public string ProfitMargin { get; set; }
    }

    public class IncomeStatementGroup
    {
        public string GroupName { get; set; } = string.Empty;
        public List<IncomeStatementAccount> Accounts { get; set; } = new();
        public decimal? Total { get; set; }
    }

    public class IncomeStatementAccount
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public decimal? Balance { get; set; }
    }

}
