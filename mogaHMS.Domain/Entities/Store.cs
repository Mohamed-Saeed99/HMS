using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Store : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }

        public int? StoreTypeId { get; set; }
        public StoreType StoreType { get; set; } = default!;

        public int AccountId { get; set; }
        public AccountTree Account { get; set; }
    }
}
