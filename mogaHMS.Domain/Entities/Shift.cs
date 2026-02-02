using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Shift : BaseEntity
    {
        public decimal? TotalAmount { get; set; }
        [MaxLength(350)]
        public string ClosedBy { get; set; } = string.Empty;
        public DateTime? ClosedAt { get; set; }
        public DateTime OpenedAt { get; set; }
        public bool IsOpen { get; set; }
        public List<ShiftMedicalService> MedicalServices { get; set; } = new();
    }

    public class ShiftMedicalService : BaseEntity
    {
        public int ShiftId { get; set; }
        public Shift Shift { get; set; } = default!;
        public int? DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public int? MedicalServiceId { get; set; }
        public string? MedicalServiceName { get; set; }

        public int Count { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalPrice { get; set; }
    }

}
