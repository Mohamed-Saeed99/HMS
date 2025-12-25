using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class GetSupplierPerformanceResponse
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<SupplierPerformanceDto> SuppliersPerformance { get; set; }
    }

    public class SupplierPerformanceDto
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string AccountCode { get; set; }
        public int TotalOrders { get; set; }
        public int TotalReceipts { get; set; }
        public decimal TotalPurchaseValue { get; set; }
        public decimal AverageOrderValue { get; set; }
        public double ExecutionRate { get; set; }
        public DateTime? LastTransactionDate { get; set; }
    }
}
