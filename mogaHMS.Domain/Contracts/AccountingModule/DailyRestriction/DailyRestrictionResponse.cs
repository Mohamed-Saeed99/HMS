using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction
{
    public class DailyRestrictionResponse : BaseEntity
    {
        public string RestrictionNumber { get; set; }
        public DateTime? RestrictionDate { get; set; }
        public string? RestrictionType { get; set; }
        //public string? RestrictionTypeName { get; set; }

        public string? AccountingGuidance { get; set; }
        //public string? AccountingGuidanceName { get; set; }
        public string? Description { get; set; }

        public bool IsDeleted { get; set; }
        public bool IsFromTransaction { get; set; }

        public bool IsPosted { get; set; }
        public DateTime? PostedDate { get; set; }

        public List<DailyRestrictionDetailResponse> Details { get; set; } = [];
    }
    public class DailyRestrictionDetailResponse
    {
        public int Id { get; set; }
        public int? AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public string From { get; set; }
        public string To { get; set; }

        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; }
        public string? Note { get; set; }
    }
}
