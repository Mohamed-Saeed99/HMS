using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports
{
    public interface ICashFlowReportService
    {
        Task<ApiResponse<CashFlowReportDto>> GetCashFlowReportAsync(int year, CancellationToken cancellationToken = default);
        //Task<ApiResponse<GetOverdueCustomersResponse>> GetOverdueCustomersAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
        //Task<ApiResponse<GetDebtAgingResponse>> GetDebtAgingReportAsync(DateTime from, DateTime to, int? customerId, CancellationToken cancellationToken = default);

    }
}
