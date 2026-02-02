using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class ItemUnit : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Item> Items { get; set; } = [];
    }
}
