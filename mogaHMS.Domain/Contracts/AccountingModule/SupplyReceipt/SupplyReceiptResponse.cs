using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.SupplyReceipt
{
    public class SupplyReceiptResponse : BaseEntity
    {
        public string SupplyReceiptNumber { get; set; }
        public int TreasuryId { get; set; }
        public string? TreasuryName { get; set; }
        public DateTime? Date { get; set; }
        public string? ReceivedFrom { get; set; }
        public string? AccountNumber { get; set; }
        public int? AccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; }
        public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();

        public bool HasInvoice { get; set; }
        public int? InvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}
