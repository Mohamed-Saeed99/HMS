using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports
{
    public interface ISupplierReportService
    {
        Task<ApiResponse<ActiveSuppliersReportResponse>> GetActiveSuppliersReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
        Task<ApiResponse<GetSupplierPerformanceResponse>> GetSupplierPerformanceReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    }
}
