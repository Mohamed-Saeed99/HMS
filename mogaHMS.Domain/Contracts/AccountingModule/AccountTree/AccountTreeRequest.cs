using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.AccountTree
{
    public class AccountTreeRequest
    {
        public int? ParentAccountId { get; set; }
        public string NameAR { get; set; }
        public string NameEN { get; set; }
        public int AccountLevel { get; set; }
        public string? AccountType { get; set; }
        public bool IsParent { get; set; }
        public bool AllowPosting { get; set; }
        public bool IsActive { get; set; } = true;
        public int? CostCenterId { get; set; }
        public Double? PreDebit { get; set; }
        public Double? PreCredit { get; set; }
        public AccountNature AccountNature { get; set; }
    }

    public class LeadImportRequest
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
