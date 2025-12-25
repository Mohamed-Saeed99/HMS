using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class GetOverdueCustomersResponse
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal TotalOverdueAmount { get; set; }
        public int TotalCustomers { get; set; }
        public List<OverdueCustomerDto> Data { get; set; } = new();
    }

    public class OverdueCustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int TotalInvoices { get; set; }
        public decimal TotalDueAmount { get; set; }
        public int AverageDelayDays { get; set; }
        public List<OverdueInvoiceDto> Invoices { get; set; } = new();
    }

    public class OverdueInvoiceDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal RemainingAmount { get; set; }
        public int DaysDelayed { get; set; }
    }
}
