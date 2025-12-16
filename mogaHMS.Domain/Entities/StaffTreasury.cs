using mogaHMS.Domain.Constants;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    [Table("StaffTreasuries", Schema = SchemaNames.Accounting)]
    public class StaffTreasury
    {
        public int Id { get; set; }
        public int StaffId { get; set; }
        public Staff Staff { get; set; } = default!;

        public int TreasuryId { get; set; }
        public Treasury Treasury { get; set; } = default!;
    }
}
