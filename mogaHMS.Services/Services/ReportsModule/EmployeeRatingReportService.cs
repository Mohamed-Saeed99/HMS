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
    public class EmployeeRatingReportService : IEmployeeRatingReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EmployeeRatingReportService> _logger;

        public EmployeeRatingReportService(IUnitOfWork unitOfWork, ILogger<EmployeeRatingReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<List<EmployeeRatingDto>>> GetEmployeeRatingsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var repo = _unitOfWork.Repository<Staff>();
                var attendanceRepo = _unitOfWork.Repository<Attendance>();

                var employees = await repo.Query()
                    .Include(s => s.JobDepartment)
                    .Include(s => s.JobTitle)
                    .Select(s => new
                    {
                        Staff = s,
                    })
                    .ToListAsync(cancellationToken);

                var employeeRatings = new List<EmployeeRatingDto>();

                foreach (var emp in employees)
                {

                    var attendances = await attendanceRepo.Query()
                        .Where(a => a.StaffId == emp.Staff.Id)
                        .ToListAsync(cancellationToken);

                    double totalDiscount = attendances
                        .Where(a => a.AdditionalOrDiscount.HasValue && a.AdditionalOrDiscount < 0)
                        .Sum(a => a.AdditionalOrDiscount.Value);

                    double baseRate = 100;
                    double adjustedRate = baseRate + totalDiscount;

                    if (adjustedRate < 0) adjustedRate = 0;


                    employeeRatings.Add(new EmployeeRatingDto
                    {
                        Id = emp.Staff.Id,
                        FullName = emp.Staff.FullName,
                        JobTitle = emp.Staff.JobTitle?.Name ?? "",
                        Department = emp.Staff.JobDepartment?.Name ?? "",
                        HireDate = emp.Staff.HireDate,
                        Rate = adjustedRate
                    });
                }

                return ApiResponse<List<EmployeeRatingDto>>.Success(AppErrors.Success, employeeRatings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee ratings report");
                return ApiResponse<List<EmployeeRatingDto>>.Failure(AppErrors.TransactionFailed);
            }
        }

    }
}
