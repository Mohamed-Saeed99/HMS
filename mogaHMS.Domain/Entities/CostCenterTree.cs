using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class CostCenterTree : BaseEntity
{
    public string CostCenterNumber { get; set; } = string.Empty;
    public string NameAR { get; set; } = string.Empty;
    public string? NameEN { get; set; }
    public int? ParentCostCenterId { get; set; }
    public CostCenterTree? ParentCostCenter { get; set; }
    public ICollection<CostCenterTree> Children { get; set; } = new List<CostCenterTree>();
    public int CostLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsParent { get; set; } = false;
    public bool AllowPosting { get; set; } = true;
    public bool IsExpenses { get; set; } = false;
    public int? DisplayOrder { get; set; }
    public ICollection<AccountTree>? LinkedAccounts { get; set; } = new List<AccountTree>();
}
