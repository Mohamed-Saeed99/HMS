using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.DisbursementRequest
{
    public class DisbursementToReturnResponse
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int? TargetId { get; set; }
        public string? TargetName { get; set; }
        public List<string> ItemsNames { get; set; } = [];
    }
}
