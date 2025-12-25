using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports;

public interface IReportService
{
    Task<ApiResponse<List<MedicalServiceReportResult>>> GetMedicalServicesReportAsync(GetMedicalServicesReportRequest request, CancellationToken cancellationToken = default);
}
