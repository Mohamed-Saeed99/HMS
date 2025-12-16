using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }

        //public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();


        // Navigation properties
        public ICollection<Treasury> Treasuries { get; set; } = new List<Treasury>();
    }
}
