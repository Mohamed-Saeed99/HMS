using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class DailyRestriction : BaseEntity
    {
        public string RestrictionNumber { get; set; } = string.Empty;
        public DateTime? RestrictionDate { get; set; }
        public AccountingGuidances AccountingGuidance { get; set; }
        public RestrictionTypes RestrictionType { get; set; }
        public string? Description { get; set; }
        public string? DocumentNumber { get; set; }
        public bool IsPosted { get; set; } = false;
        public DateTime? PostedDate { get; set; }
        public bool IsFromTransaction { get; set; } = true;
        public ICollection<DailyRestrictionDetail> Details { get; set; } = new List<DailyRestrictionDetail>();
    }
}
