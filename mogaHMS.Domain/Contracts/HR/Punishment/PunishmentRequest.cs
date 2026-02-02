using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.Punishment
{
    public class PunishmentRequest
    {
        public int StaffId { get; set; }
        public string PunishmentType { get; set; } = null!;
        public string? DeductionReason { get; set; }
        public decimal? DeductionAmount { get; set; }
        public DateTime? PunishmentDate { get; set; }
        public string? Notes { get; set; }
    }

}
