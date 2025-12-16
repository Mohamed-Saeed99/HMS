using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.AccountingModule.DispensePermission
{
    public class DispensePermissionRequest
    {
        public DateTime? Date { get; set; }
        public int TreasuryId { get; set; }
        public string? DispenseTo { get; set; }
        public string? Notes { get; set; }
        public int AccountId { get; set; }
        public int CostCenterId { get; set; }
        public decimal Amount { get; set; }

        public bool HasReceiptPermission { get; set; } = false;
        public int? ReceiptPermissionId { get; set; }
    }
}
