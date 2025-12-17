using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.ProcurementModule.Supplier
{
    public class SupplierRequest
    {
        public int? AccountId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? ResponsibleName1 { get; set; }
        public string? ResponsibleName2 { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? TaxNumber { get; set; }
        public string? Job { get; set; }
        public string? Fax1 { get; set; }
        public string? Fax2 { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? Notes { get; set; }

        public string PaymentType { get; set; }
        public decimal? CreditLimit { get; set; }
    }

    public class SupplierResponse : BaseEntity
    {
        public int Id { get; set; }
        public int? AccountId { get; set; }
        public int? AccountName { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? ResponsibleName1 { get; set; }
        public string? ResponsibleName2 { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? TaxNumber { get; set; }
        public string? Job { get; set; }
        public string? Fax1 { get; set; }
        public string? Fax2 { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
        public string PaymentType { get; set; }
        public decimal? CreditLimit { get; set; }
    }
}
