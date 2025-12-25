using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class ActiveSuppliersReportResponse
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalSuppliers { get; set; }
        public decimal TotalValue { get; set; }
        public List<ActiveSupplierDto> ActiveSuppliers { get; set; } = new();
    }

    public class ActiveSupplierDto
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string AccountCode { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public int TotalOrders { get; set; }
        public int TotalReceipts { get; set; }
        public decimal TotalPurchaseValue { get; set; }
        public DateTime? LastTransactionDate { get; set; }
    }
}
