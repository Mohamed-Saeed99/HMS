using mogaHMS.Domain.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    [Table("Punishments", Schema = SchemaNames.HR)]
    public class Punishment : BaseEntity
    {

        public int StaffId { get; set; }

        public PunishmentTypes PunishmentType { get; set; }

        public string? DeductionReason { get; set; }

        public decimal? DeductionAmount { get; set; }

        public DateTime? PunishmentDate { get; set; }

        public int? WorkflowStatusId { get; set; }

        public string? Notes { get; set; }

        [ForeignKey(nameof(StaffId))]
        public virtual Staff Staff { get; set; } = null!;
    }
}
