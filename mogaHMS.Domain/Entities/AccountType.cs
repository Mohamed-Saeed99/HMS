using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class AccountType : BaseEntity
    {
        public string NameAR { get; set; } = string.Empty;
        public string NameEN { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<AccountTree> Accounts { get; set; } = new List<AccountTree>();
    }
}
