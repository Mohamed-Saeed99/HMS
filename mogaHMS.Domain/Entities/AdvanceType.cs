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
    [Table("AdvanceTypes", Schema = SchemaNames.HR)]
    public class AdvanceType
    {
        [Key]
        public int AdvanceTypeId { get; set; }

        [MaxLength(250)]
        public string NameAR { get; set; }


        [MaxLength(250)]
        public string NameEN { get; set; }


        [MaxLength(250)]
        public string Code { get; set; }


        [MaxLength(750)]
        public string Notes { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
