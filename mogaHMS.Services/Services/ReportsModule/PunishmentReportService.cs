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
    public class PunishmentReportService : IPunishmentReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PunishmentReportService> _logger;

        public PunishmentReportService(IUnitOfWork unitOfWork, ILogger<PunishmentReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<List<PunishmentReportDto>>> GetEmployeePunishmentsByNameAsync(
            string employeeName,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _unitOfWork.Repository<Punishment>().Query()
                    .Include(p => p.Staff)
                        .ThenInclude(s => s.JobTitle)
                    .Include(p => p.Staff)
                        .ThenInclude(s => s.JobDepartment)
                    .Where(p => p.Staff.FullName.Contains(employeeName))
                    .Select(p => new PunishmentReportDto
                    {
                        PunishmentId = p.Id,
                        EmployeeId = p.StaffId,
                        EmployeeName = p.Staff.FullName,
                        JobTitle = p.Staff.JobTitle != null ? p.Staff.JobTitle.Name : "",
                        Department = p.Staff.JobDepartment != null ? p.Staff.JobDepartment.Name : "",
                        PunishmentType = p.PunishmentType.ToString(),
                        DeductionReason = p.DeductionReason,
                        DeductionAmount = p.DeductionAmount,
                        PunishmentDate = p.PunishmentDate,
                        Notes = p.Notes
                    });

                var punishments = await query.ToListAsync(cancellationToken);

                return ApiResponse<List<PunishmentReportDto>>.Success(AppErrors.Success, punishments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching punishments for employee '{employeeName}'");
                return ApiResponse<List<PunishmentReportDto>>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
