using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class FinancialAnalysisResponse
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }

        public decimal TotalAssets { get; set; }
        public decimal TotalLiabilities { get; set; }
        public decimal TotalEquity { get; set; } // derived

        // Optional liquidity fields (may be approximate)
        public decimal CurrentAssets { get; set; }
        public decimal CurrentLiabilities { get; set; }
        public decimal Inventory { get; set; }

        // Ratios
        public decimal NetProfitMargin { get; set; }     // net profit / revenue
        public decimal ReturnOnAssets { get; set; }      // net profit / assets
        public decimal DebtToEquityRatio { get; set; }   // liabilities / equity
        public decimal CurrentRatio { get; set; }        // current assets / current liabilities
        public decimal QuickRatio { get; set; }          // (current assets - inventory) / current liabilities

        // Metadata
        public bool IsApproximate { get; set; }         // true if some inputs were approximated or derived
        public List<string> Notes { get; set; } = new();
    }
}
