using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.CostCenterTree
{
    public class CostCenterTreeResponse
    {
        public int Id { get; set; }
        public string CostCenterNumber { get; set; }
        public string NameAR { get; set; }
        public string NameEN { get; set; }
        public int? ParentCostCenterId { get; set; }
        public string? ParentName { get; set; }
        public int CostLevel { get; set; }
        public bool IsParent { get; set; }
        public bool AllowPosting { get; set; }
        public bool IsActive { get; set; }
        public bool IsExpenses { get; set; }
        public int? DisplayOrder { get; set; }
        public List<CostCenterTreeResponse>? Children { get; set; }
    }
}
