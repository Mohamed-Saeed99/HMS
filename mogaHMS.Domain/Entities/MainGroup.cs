using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class MainGroup : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<ItemGroup> ItemGroups { get; set; } = [];
    }
}
