using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class CashFlowReportDto
    {
        public int Year { get; set; }
        public decimal NetProfit { get; set; }
        public decimal OperatingCashFlow { get; set; }
        public decimal InvestingCashFlow { get; set; }
        public decimal FinancingCashFlow { get; set; }
        public decimal BeginningCash { get; set; }
        public decimal EndingCash { get; set; }
        public List<CashFlowDetail> Details { get; set; }
    }
    public class CashFlowDetail
    {
        public string AccountName { get; set; } = "";
        public decimal Amount { get; set; }

        public CashFlowDetail(string accountName, decimal amount)
        {
            AccountName = accountName;
            Amount = amount;
        }
    }
}
