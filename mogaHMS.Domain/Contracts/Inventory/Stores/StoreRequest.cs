using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.Stores
{
    public class StoreRequest
    {
        public int AccountId { get; set; }
        public string Name { get; set; }
        public string? Code { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }

        public int? StoreTypeId { get; set; }


    }
}
