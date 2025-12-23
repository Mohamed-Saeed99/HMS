using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class JobDepartment : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public StatusTypes Status { get; set; } = StatusTypes.Active;

        public int? AccountId { get; set; }
        public AccountTree? Account { get; set; } = default!;
    }
}
