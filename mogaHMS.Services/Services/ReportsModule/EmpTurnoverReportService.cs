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
    public class EmpTurnoverReportService(IUnitOfWork unitOfWork, ILogger<EmpTurnoverReportService> logger)
            : IEmpTurnoverReportService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<EmpTurnoverReportService> _logger = logger;

        public async Task<ApiResponse<EmpTurnoverReportDto>> GetEmployeeTurnoverAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var repo = _unitOfWork.Repository<Staff>();

                var employees = await repo.Query()
                    .Include(s => s.JobDepartment)
                    .Include(s => s.JobTitle)
                    .Select(s => new EmpTurnoverRowDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        JobTitle = s.JobTitle != null ? s.JobTitle.Name : "",
                        Department = s.JobDepartment != null ? s.JobDepartment.Name : "",
                        HireDate = s.HireDate,
                        ResignationDate = s.ResignationDate,
                        Status = s.Status.ToString()
                    })
                    .ToListAsync(cancellationToken);

                int totalEmployees = employees.Count;
                int resignedEmployees = employees.Count(e => e.ResignationDate != null);

                decimal turnoverRate = totalEmployees == 0 ? 0 :
                    Math.Round((decimal)resignedEmployees / totalEmployees * 100, 2);

                var result = new EmpTurnoverReportDto
                {
                    Employees = employees,
                    TotalEmployees = totalEmployees,
                    ResignedEmployees = resignedEmployees,
                    TurnoverRate = turnoverRate
                };

                return ApiResponse<EmpTurnoverReportDto>.Success(AppErrors.Success, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Employee Turnover Report");
                return ApiResponse<EmpTurnoverReportDto>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
