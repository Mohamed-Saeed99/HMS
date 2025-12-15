using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    public class PatientMedicalHistory : BaseEntity
    {
        public string Description { get; set; } = string.Empty;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = default!;

    }
}
