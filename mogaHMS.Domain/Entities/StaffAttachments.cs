using mogaHMS.Domain.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    [Table("StaffAttachments", Schema = SchemaNames.HR)]
    public class StaffAttachments : BaseEntity
    {
        [MaxLength(1000)]
        public string FileUrl { get; set; } = string.Empty;

        public int StaffId { get; set; }
        public Staff Staff { get; set; } = default!;
    }
}
