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
    public class AttendanceReportService : IAttendanceReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AttendanceReportService> _logger;

        public AttendanceReportService(IUnitOfWork unitOfWork, ILogger<AttendanceReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<List<AttendanceReportDto>>> GetAttendanceByMonthYearAsync(
            int month, int year,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _unitOfWork.Repository<Attendance>().Query()
                    .Include(a => a.Staff)
                        .ThenInclude(s => s.JobTitle)
                    .Include(a => a.Staff)
                        .ThenInclude(s => s.JobDepartment)
                    .Include(a => a.Branch)
                    .Where(a => a.Month == month && a.Year == year)
                    .Select(a => new AttendanceReportDto
                    {
                        AttendanceId = a.Id,
                        EmployeeId = a.StaffId,
                        EmployeeName = a.Staff.FullName,
                        JobTitle = a.Staff.JobTitle != null ? a.Staff.JobTitle.Name : "",
                        Department = a.Staff.JobDepartment != null ? a.Staff.JobDepartment.Name : "",
                        BranchName = a.Branch != null ? a.Branch.Name : "",
                        Month = a.Month,
                        Year = a.Year,
                        ShiftHours = a.ShiftHours,
                        DaysNumbers = a.DaysNumbers,
                        RequiredHours = a.RequiredHours,
                        FingerprintHours = a.FinerprintHours,
                        ActualDays = a.ActualDays,
                        OfficalHolidays = a.OfficalHolidays,
                        Fridays = a.Fridays,
                        TotalDays = a.TotalDays,
                        AdditionalOrDiscount = a.AdditionalOrDiscount,
                        NetDays = a.NetDays,
                        Status = a.Status.ToString()
                    });

                var attendances = await query.ToListAsync(cancellationToken);

                return ApiResponse<List<AttendanceReportDto>>.Success(AppErrors.Success, attendances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching attendance for Month {month}, Year {year}");
                return ApiResponse<List<AttendanceReportDto>>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
