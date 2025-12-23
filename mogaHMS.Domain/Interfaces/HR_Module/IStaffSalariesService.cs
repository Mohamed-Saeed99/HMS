using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.HR_Module
{
    public interface IStaffSalariesService
    {
        Task<ApiResponse<List<EmployeeSalary>>> CalculateStaffSalaries(DateTime Date, CancellationToken cancellationToken);
        Task<ApiResponse<bool>> AddStaffSalaries(List<EmployeeSalary> Salaries, CancellationToken cancellationToken);
        Task<ApiResponse<DataTable>> GetAllStaffSalariesAsync(SearchRequest filter);
    }

}
