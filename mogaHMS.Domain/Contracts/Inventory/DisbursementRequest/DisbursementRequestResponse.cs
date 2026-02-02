using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Inventory.DisbursementRequest
{
    public class DisbursementRequestResponse : BaseEntity
    {
        public string Number { get; set; }
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; }
        //public int? JobDepartmentId { get; set; }
        //public string? JobDepartmentName { get; set; }
        public int? TargetId { get; set; }
        public string? TargetName { get; set; }
        public string Type { get; set; }
        public List<DisbursementItemResponse> Items { get; set; } = new List<DisbursementItemResponse>();
    }

    public class DisbursementItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAfterTax { get; set; }
        public string? Unit { get; set; }
    }
}
