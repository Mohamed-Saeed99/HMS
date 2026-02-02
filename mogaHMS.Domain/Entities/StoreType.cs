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
    [Table("StoreTypes", Schema = SchemaNames.Inventory)]
    public class StoreType : BaseEntity
    {
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
