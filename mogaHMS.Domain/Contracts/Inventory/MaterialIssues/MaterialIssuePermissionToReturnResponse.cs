using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.MaterialIssues
{
    public class MaterialIssuePermissionToReturnResponse
    {
        public int Id { get; set; }
        public string Number { get; set; }
        //public string? JobDepartmentName { get; set; }
        public string StoreName { get; set; }

        public string? TargetName { get; set; }
        public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();
    }
}
