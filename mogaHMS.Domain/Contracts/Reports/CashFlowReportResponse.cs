using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class CashFlowReportResponse
    {
        public decimal? OperatingActivities { get; set; }   // التدفقات التشغيلية
        public decimal? InvestingActivities { get; set; }   // التدفقات الاستثمارية
        public decimal? FinancingActivities { get; set; }   // التدفقات التمويلية
        public decimal? NetCashFlow => OperatingActivities + InvestingActivities + FinancingActivities;
    }

}
