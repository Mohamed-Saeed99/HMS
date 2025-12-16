using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.SupplyReceipt
{
    public class SupplyReceiptRequest
    {
        public int TreasuryId { get; set; }
        public DateTime Date { get; set; }
        public string? ReceivedFrom { get; set; }
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public int? CostCenterId { get; set; }

        public bool HasInvoice { get; set; }
        public int? InvoiceId { get; set; }
        public string PaymentType { get; set; }
    }
}
