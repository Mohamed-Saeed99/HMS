using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Labs;

public class AddLabResultRequest
{
    public int LabOrderId { get; set; }
    public int MedicalServiceDetailId { get; set; }

    public string? ResultValue { get; set; }
    public string? Unit { get; set; }
    public string? ReferenceRange { get; set; }
    public bool? IsAbnormal { get; set; }
}

