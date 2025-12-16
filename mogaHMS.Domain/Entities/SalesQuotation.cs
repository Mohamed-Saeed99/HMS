using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class SalesQuotation : BaseEntity
    {
        public string QuotationNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public string? ValidityPeriod { get; set; }

        public List<PaymentTerm> PaymentTerms { get; set; } = new();

        public bool IsTaxIncluded { get; set; }

        public ICollection<QuotationItem> Items { get; set; } = [];

        public int? TaxId { get; set; }

        public Tax? Tax { get; set; }

        public string? Description { get; set; }

        public decimal Subtotal => Items?.Sum(i => i.Quantity * i.UnitPrice) ?? 0;

        public decimal TaxPercentage => Tax?.Percentage ?? 0;

        public decimal TaxAmount => IsTaxIncluded ? (Subtotal * (TaxPercentage / 100)) : 0;

        public decimal TotalWithTax => Subtotal + TaxAmount;

        public Invoice? Invoice { get; set; }

        public bool IsPaymentTermsValid()
        {
            var totalPercentage = PaymentTerms.Sum(p => p.Percentage);
            return totalPercentage == 100;
        }
    }

    public class QuotationItem : BaseEntity
    {
        public int QuotationId { get; set; }
        public SalesQuotation Quotation { get; set; } = null!;
        public int ItemId { get; set; }
        public Item? Item { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class PaymentTerm : BaseEntity
    {
        public int QuotationId { get; set; }
        public SalesQuotation Quotation { get; set; } = null!;
        public decimal Percentage { get; set; }
        public string Condition { get; set; } = string.Empty;
    }


    public class InvoiceItem : BaseEntity
    {
        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        public int ItemId { get; set; }
        public Item? Item { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public int? WithholdingTaxId { get; set; }
        public Tax? WithholdingTax { get; set; }

        public decimal LineTotal { get; set; }
        public decimal ItemWithholdingTaxAmount { get; set; }
    }


    [Table("SalesInvoicePayments", Schema = "Sales")]
    public class InvoicePayment : BaseEntity
    {
        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentType PaymentType { get; set; }
        public string? DocumentNumber { get; set; }
    }
}
