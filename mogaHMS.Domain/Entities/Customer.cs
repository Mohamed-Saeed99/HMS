using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; } // العنوان 
        public string? PhoneNumber { get; set; } // هاتف العميل
        public string? TaxNumber { get; set; } // الرقم الضريبي
        public string? CommercialRegistration { get; set; } // السجل التجاري 
        public string? Email { get; set; }
        public PaymentType PaymentType { get; set; } = PaymentType.Cash;
        public decimal CreditLimit { get; set; } = 0;


        public int? AccountId { get; set; }
        [ForeignKey("AccountId")]
        public AccountTree? Account { get; set; }

        //public int CurrencyId { get; set; }
        //public Currency Currency { get; set; } = null!;
        // public ICollection<CustomerInvoice> Invoices { get; set; } = new HashSet<CustomerInvoice>();
        //public ICollection<CustomerPayment> Payments { get; set; } = new HashSet<CustomerPayment>();
    }
}
