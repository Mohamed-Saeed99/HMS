using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.Treasury
{
    public class TreasuryResponse : BaseEntity
    {
        public int AccountId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? Currency { get; set; }
        public decimal OpeningBalance { get; set; }
        //public List<PartialMovementResponse> Movements { get; set; } = [];
    }
}
