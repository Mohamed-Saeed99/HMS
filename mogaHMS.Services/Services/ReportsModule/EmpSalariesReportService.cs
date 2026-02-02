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
    public class EmpSalariesReportService(IUnitOfWork unitOfWork, ILogger<EmpSalariesReportService> logger) : IEmpSalariesReportService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<EmpSalariesReportService> _logger = logger;

        public async Task<ApiResponse<List<EmpSalaryReportDto>>> GetAllEmpSalariesAsync(
     int month, int year,
     CancellationToken cancellationToken = default)
        {
            try
            {
                var staffRepo = _unitOfWork.Repository<Staff>();
                var punishmentRepo = _unitOfWork.Repository<Punishment>();
                var attendanceRepo = _unitOfWork.Repository<Attendance>();

                var startDate = new DateTime(year, month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var daysInMonth = DateTime.DaysInMonth(year, month);

                var staffList = await staffRepo.Query()
                    .Include(s => s.JobTitle)
                    .Include(s => s.JobDepartment)
                    .ToListAsync(cancellationToken);

                var punishments = await punishmentRepo.Query()
                    .Where(p => p.PunishmentDate.HasValue
                                && p.PunishmentDate.Value >= startDate
                                && p.PunishmentDate.Value <= endDate)
                    .ToListAsync(cancellationToken);

                var attendances = await attendanceRepo.Query()
                    .Where(a => a.Month == month && a.Year == year)
                    .ToListAsync(cancellationToken);

                var employees = staffList.Select(s =>
                {
                    var totalPunishments = punishments
                        .Where(p => p.StaffId == s.Id)
                        .Sum(p => p.DeductionAmount ?? 0);

                    var attendance = attendances.FirstOrDefault(a => a.StaffId == s.Id);
                    var dailyRate = (s.BasicSalary ?? 0) / Convert.ToDecimal(daysInMonth);
                    var attendanceAdjustment = attendance != null
                        ? dailyRate * Convert.ToDecimal(attendance.AdditionalOrDiscount ?? 0)
                        : 0;

                    return new EmpSalaryReportDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        JobTitle = s.JobTitle?.Name ?? "",
                        Department = s.JobDepartment?.Name ?? "",
                        Status = s.Status.ToString(),
                        BasicSalary = s.BasicSalary,
                        Allowances = s.Allowances,
                        Deductions = s.Deductions,
                        Tax = s.Tax,
                        Insurance = s.Insurance,
                        Punishments = totalPunishments,
                        AttendanceAdjustment = attendanceAdjustment,
                        NetSalary = (s.BasicSalary ?? 0)
                                    + s.Allowances
                                    - (s.Deductions ?? 0)
                                    - totalPunishments
                                    + attendanceAdjustment
                    };
                }).ToList();

                return ApiResponse<List<EmpSalaryReportDto>>.Success(AppErrors.Success, employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee salaries report");
                return ApiResponse<List<EmpSalaryReportDto>>.Failure(AppErrors.TransactionFailed);
            }
        }




    }
}
