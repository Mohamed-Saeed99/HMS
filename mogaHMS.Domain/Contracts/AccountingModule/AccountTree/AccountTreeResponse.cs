using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.AccountTree
{
    public class AccountTreeResponse
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public int? ParentAccountId { get; set; }
        public string? ParentAccountName { get; set; }
        public string NameAR { get; set; }
        public string? NameEN { get; set; }
        public int AccountLevel { get; set; }
        public string? AccountType { get; set; }
        public string? AccountTypeName { get; set; }
        public Double? PreCredit { get; set; }
        public Double? PreDebit { get; set; }
        public bool AllowPosting { get; set; }
        public bool IsParent { get; set; }
        public bool IsActive { get; set; }
        public AccountNature AccountNature { get; set; }
        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; }
        public List<AccountTreeResponse>? Children { get; set; }
    }
}
