using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Ward : BaseEntity
    {
        required
        public string Name { get; set; }
        public ICollection<Room> Rooms { get; set; } = new HashSet<Room>();
    }
}
