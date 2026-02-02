using mogaHMS.Domain.Contracts.HR.EmployeeAdvance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.HR_Module
{
    public interface IVacationService
    {
        Task<ApiResponse<PagedResponse<EmployeeVacationDto>>> GetAllEmployeeVacationsDataAsync(
            SearchRequest searchRequest,
            CancellationToken cancellationToken = default);
        List<EmployeeVacationDto> GetVacationsByEmployeeId(int employeeId, SearchRequest SearchModel);
        Task<ApiResponse<string>> AddNewEmployeeVacation(int EmployeeId, EmployeeVacationDto model, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> EditVacation(int EmployeeId, EmployeeVacationDto model);
        Task<ApiResponse<string>> DeleteVacation(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> ApproveEmployeeVacation(int VacationId, int EmployeeId, bool ApproveStatus);
    }
}
