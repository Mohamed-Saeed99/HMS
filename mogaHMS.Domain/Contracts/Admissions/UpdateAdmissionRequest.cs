using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Admissions;

public class UpdateAdmissionStatusRequest
{

    public AdmissionStatus Status { get; set; }

    public string? Notes { get; set; }
    public DateTime? DischargeDate { get; set; }
    public string? DischargeSummary { get; set; }
}
