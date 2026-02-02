using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.CostCenterTree
{
    public class CostCenterTreeRequest
    {
        public int? ParentCostCenterId { get; set; }
        public string? CostCenterNumber { get; set; }
        public string NameAR { get; set; } = string.Empty;
        public string? NameEN { get; set; }
        public int CostLevel { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public bool IsParent { get; set; } = false;
        public bool AllowPosting { get; set; } = true;
        public bool IsExpenses { get; set; } = false;
        public int? DisplayOrder { get; set; }
    }
}
