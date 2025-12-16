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
    [Table("AccountingGuidances", Schema = SchemaNames.Accounting)]
    public class AccountingGuidance : BaseEntity
    {
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
    }
}
