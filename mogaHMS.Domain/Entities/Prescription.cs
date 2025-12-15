using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class Prescription : BaseEntity
{
    public int EncounterId { get; set; }
    public PrescriptionStatus Status { get; set; }

    public Encounter Encounter { get; set; } = default!;
}