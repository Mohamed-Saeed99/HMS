using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports
{
    public interface IVacationReportService
    {
        Task<ApiResponse<List<VacationReportDto>>> GetEmployeeVacationsByNameAsync(
            string employeeName,
            CancellationToken cancellationToken = default);
    }
}
