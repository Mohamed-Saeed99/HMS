using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule
{
    public class VacationReportService : IVacationReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<VacationReportService> _logger;

        public VacationReportService(IUnitOfWork unitOfWork, ILogger<VacationReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<List<VacationReportDto>>> GetEmployeeVacationsByNameAsync(
            string employeeName,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _unitOfWork.Repository<Vacation>().Query()
                    .Include(v => v.Staff)
                        .ThenInclude(s => s.JobTitle)
                    .Include(v => v.Staff)
                        .ThenInclude(s => s.JobDepartment)
                    .Where(v => v.Staff.FullName.Contains(employeeName))
                    .Select(v => new VacationReportDto
                    {
                        VacationId = v.VacationId,
                        EmployeeId = v.StaffId,
                        EmployeeName = v.Staff.FullName,
                        JobTitle = v.Staff.JobTitle != null ? v.Staff.JobTitle.Name : "",
                        Department = v.Staff.JobDepartment != null ? v.Staff.JobDepartment.Name : "",
                        Type = v.Type,
                        FromDate = v.FromDate,
                        ToDate = v.ToDate,
                        Period = v.Period,
                        Notes = v.Notes
                    });

                var vacations = await query.ToListAsync(cancellationToken);
                return ApiResponse<List<VacationReportDto>>.Success(AppErrors.Success, vacations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching vacations for employee '{employeeName}'");
                return ApiResponse<List<VacationReportDto>>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
