using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports;

public class GetMedicalServicesReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public int? DepartmentId { get; set; }
    public int? DoctorId { get; set; }

    public MedicalServiceScope? ServiceType { get; set; }

    public PaymentMethodType? PaymentMethod { get; set; }
}

public class MedicalServiceReportResult
{
    public int MedicalServiceId { get; set; }
    public string MedicalServiceName { get; set; } = string.Empty;

    public MedicalServiceScope? ServiceType { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public int? TotalCount { get; set; }
    public decimal? TotalRevenue { get; set; }
    public decimal? AveragePrice { get; set; }
}
