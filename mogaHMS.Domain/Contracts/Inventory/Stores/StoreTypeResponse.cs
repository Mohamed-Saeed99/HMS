using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.Stores
{
    public class StoreTypeResponse : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
    }
}
