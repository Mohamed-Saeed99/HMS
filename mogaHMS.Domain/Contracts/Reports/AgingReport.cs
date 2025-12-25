using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class DebtAgingRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? CustomerId { get; set; }
    }

    public class GetDebtAgingResponse
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<DebtAgingCustomerDto> Customers { get; set; } = new();
        public decimal TotalAmount { get; set; }
    }

    public class DebtAgingCustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal Range0To30 { get; set; }
        public decimal Range30To60 { get; set; }
        public decimal Range60To90 { get; set; }
        public decimal RangeOver90 { get; set; }
        public decimal Total => Range0To30 + Range30To60 + Range60To90 + RangeOver90;
    }
}
