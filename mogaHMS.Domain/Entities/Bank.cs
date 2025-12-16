using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Bank : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? AccountNumber { get; set; }
        public string Currency { get; set; } = string.Empty;
        public decimal InitialBalance { get; set; } = 0M;
        public decimal CurrentBalance { get; set; } = 0M;

        public bool IsClosed { get; set; } = false;

        public DateTime? ClosedIn { get; set; }
        public int AccountId { get; set; }
        public AccountTree Account { get; set; } = default!;
    }
}
