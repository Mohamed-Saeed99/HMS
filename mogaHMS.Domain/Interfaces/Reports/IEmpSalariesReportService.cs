using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports
{
    public interface IEmpSalariesReportService
    {
        Task<ApiResponse<List<EmpSalaryReportDto>>> GetAllEmpSalariesAsync(
     int month, int year,
     CancellationToken cancellationToken = default);
    }
}
