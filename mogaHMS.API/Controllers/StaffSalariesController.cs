using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.HR_Module;
using mogaHMS.Domain.Wrappers;
using System.Data;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffSalariesController(IStaffSalariesService staffSalariesService) : SecureApiController
    {
        private readonly IStaffSalariesService _staffSalariesService = staffSalariesService;

        [HttpGet("CalculateStaffSalaries")]
        public async Task<ApiResponse<List<EmployeeSalary>>> CalculateStaffSalaries(DateTime Date, CancellationToken cancellationToken)
        {
            var results = await _staffSalariesService.CalculateStaffSalaries(Date, cancellationToken);
            return results;
        }

        [HttpPost("AddStaffSalaries")]
        public async Task<ApiResponse<bool>> AddStaffSalaries(List<EmployeeSalary> Salaries, CancellationToken cancellationToken)
        {
            var results = await _staffSalariesService.AddStaffSalaries(Salaries, cancellationToken);
            return results;
        }

        [HttpPost("GetAllStaffSalaries")]
        public async Task<ApiResponse<DataTable>> GetAllStaffSalariesAsync(SearchRequest filter)
        {
            var results = await _staffSalariesService.GetAllStaffSalariesAsync(filter);
            return results;
        }
    }
}
