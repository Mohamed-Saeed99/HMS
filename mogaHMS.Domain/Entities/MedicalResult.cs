using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class MedicalResult : BaseEntity
{
    public MedicalResultType Type { get; set; } 

    public int MedicalServiceDetailId { get; set; }
    public MedicalServiceDetail MedicalServiceDetail { get; set; } = default!;

    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileContentType { get; set; } = string.Empty;

    public string? Notes { get; set; }              // ملاحظات فنية
    public string? Diagnosis { get; set; }          // تشخيص الطبيب
    public bool? IsAbnormal { get; set; }            // هل في مشكلة؟
    public string? Recommendations { get; set; }    // اقتراحات / متابعة

    public int? PerformedById { get; set; }
    public Doctor? PerformedBy { get; set; }
}
public enum MedicalResultType
{
    Lab = 1,
    Radiology = 2
}
