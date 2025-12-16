using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.Items
{
    public class ItemGroupRequest
    {
        public string Name { get; set; }
        public int? MainGroupId { get; set; }
    }

    public class ItemGroupResponse : BaseEntity
    {
        public string Name { get; set; }
        public int? MainGroupId { get; set; }
        public string? MainGroupName { get; set; }
    }
}
