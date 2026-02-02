using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports
{
    public interface IProfitsLossesReportService
    {
        Task<List<ProfitLossItemDto>> GetProfitsAsync(int year, int month, CancellationToken cancellationToken = default);
        Task<List<ProfitLossItemDto>> GetLossesAsync(int year, int month, CancellationToken cancellationToken = default);

        Task<ProfitLossReportDto> GetProfitLossReportAsync(int year, int month, CancellationToken cancellationToken = default);
    }
}
