using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.Items
{
    public class ItemUnitRequest
    {
        public string Name { get; set; }
    }

    public class ItemUnitResponse : BaseEntity
    {
        public string Name { get; set; }

    }
}
