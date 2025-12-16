using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.Bank
{
    public class BankResponse : BaseEntity
    {
        public int AccountId { get; set; }
        public string Name { get; set; }
        public string? Code { get; set; }
        public string? AccountNumber { get; set; }
        public string Currency { get; set; }
        public decimal InitialBalance { get; set; }
    }
}
