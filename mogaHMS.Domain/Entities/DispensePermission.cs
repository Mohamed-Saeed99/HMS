using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class DispensePermission : BaseEntity
    {
        public string DispensePermissionNumber { get; set; }
        public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public string? DispenseTo { get; set; } // يصرف الي السيد:
        public string? Notes { get; set; }

        public int? TreasuryId { get; set; }
        public int? CostCenterId { get; set; }
        public int? AccountId { get; set; }
        public int? DailyRestrictionId { get; set; }

        public CostCenterTree? CostCenter { get; set; }
        public AccountTree? Account { get; set; }
        public Treasury? Treasury { get; set; }
        public DailyRestriction? DailyRestriction { get; set; } = default!;

        public bool HasReceiptPermission { get; set; } = false;
        public int? ReceiptPermissionId { get; set; }
    }
}
