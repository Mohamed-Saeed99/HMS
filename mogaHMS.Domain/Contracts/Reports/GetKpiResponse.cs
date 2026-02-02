using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class GetKpiResponse
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }

        public FinancialKpiResponse Financial { get; set; }
        public HrKpiResponse Hr { get; set; }
        public OperationalKpiResponse Operational { get; set; }
        public SalesKpiResponse Sales { get; set; }
        public InventoryKpiResponse Inventory { get; set; }

        public AnalysisSummaryResponse AnalysisSummary { get; set; }
    }

    public class FinancialKpiResponse
    {
        public decimal NetProfitMargin { get; set; }
        public decimal CollectionRate { get; set; }
        public decimal ROI { get; set; }

        public decimal ActualNetProfit { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal OperatingExpenses { get; set; }
    }

    public class HrKpiResponse
    {
        public decimal TurnoverRate { get; set; }
        public decimal AttendanceRate { get; set; }
        public decimal AverageRating { get; set; }
        public decimal AverageRatingPercentage { get; set; }

    }

    public class OperationalKpiResponse
    {
        public decimal ProductionEfficiency { get; set; }
        public decimal DefectRate { get; set; }
        public decimal OnTimeDelivery { get; set; }
    }

    public class SalesKpiResponse
    {
        public decimal SalesGrowth { get; set; }
        public decimal AverageInvoiceValue { get; set; }
        public decimal TargetAchievement { get; set; }
        public int NewCustomers { get; set; }
        public decimal CustomerRetention { get; set; }
    }

    public class InventoryKpiResponse
    {
        public decimal InventoryTurnover { get; set; }
        public decimal OverstockRatio { get; set; }
        public decimal InventoryAccuracy { get; set; }
    }

    public class AnalysisSummaryResponse
    {
        public List<string> Strengths { get; set; } = new();
        public List<string> ImprovementAreas { get; set; } = new();
        public List<string> RedZoneIndicators { get; set; } = new();
    }
}
