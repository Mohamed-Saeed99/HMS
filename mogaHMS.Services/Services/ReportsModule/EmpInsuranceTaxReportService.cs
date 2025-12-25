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
    public class EmpInsuranceTaxReportService(IUnitOfWork unitOfWork, ILogger<EmpInsuranceTaxReportService> logger) : IEmpInsuranceTaxReportService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<EmpInsuranceTaxReportService> _logger = logger;

        public async Task<ApiResponse<List<EmpInsuranceTaxReportDto>>> GetAllEmpInsuranceTaxAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var repo = _unitOfWork.Repository<Staff>();

                var employees = await repo.Query()
                    .Include(s => s.JobDepartment)
                    .Include(s => s.JobTitle)
                    .Select(s => new EmpInsuranceTaxReportDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        JobTitle = s.JobTitle != null ? s.JobTitle.Name : "",
                        Department = s.JobDepartment != null ? s.JobDepartment.Name : "",
                        Status = s.Status.ToString(),
                        BasicSalary = s.BasicSalary,

                        InsurancePercent = s.Insurance,
                        InsuranceValue = s.BasicSalary * (s.Insurance / 100m),

                        TaxPercent = s.Tax,
                        TaxValue = s.BasicSalary * (s.Tax / 100m),

                    })
                    .ToListAsync(cancellationToken);

                return ApiResponse<List<EmpInsuranceTaxReportDto>>.Success(AppErrors.Success, employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee insurance/tax report");
                return ApiResponse<List<EmpInsuranceTaxReportDto>>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
