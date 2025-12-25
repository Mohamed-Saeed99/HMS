using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReportService> _logger;
    public ReportService(IUnitOfWork unitOfWork, ILogger<ReportService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }


    public async Task<ApiResponse<List<MedicalServiceReportResult>>> GetMedicalServicesReportAsync( GetMedicalServicesReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            IQueryable<MedicalServiceDetail> query =_unitOfWork.Repository<MedicalServiceDetail>().Query(x =>
                        !x.IsDeleted &&
                        x.ServiceDate >= fromDate &&
                        x.ServiceDate <= toDate
            );

            if (request.DepartmentId.HasValue)
                query = query.Where(x => x.MedicalService.DepartmentId == request.DepartmentId.Value);

            if (request.DoctorId.HasValue)
                query = query.Where(x => x.Encounter != null && x.Encounter.DoctorId == request.DoctorId.Value);

            if (request.ServiceType.HasValue)
                query = query.Where(x => x.MedicalService.Scope == request.ServiceType.Value);

            query = query.Include(x => x.MedicalService).ThenInclude(ms => ms.Department).Include(x => x.Encounter);

            var services = await query.ToListAsync(cancellationToken);

            var result = services.GroupBy(x => x.MedicalServiceId).Select(g =>
                {
                    var service = g.First().MedicalService;

                    var totalCount = g.Count();
                    var totalRevenue = g.Sum(x => service.Price ?? 0);
                    var avgPrice = totalCount == 0 ? 0 : totalRevenue / totalCount;

                    return new MedicalServiceReportResult
                    {
                        MedicalServiceId = service.Id,
                        MedicalServiceName = service.Name,
                        ServiceType = service.Scope,
                        DepartmentName = service.Department?.Name ?? string.Empty,
                        TotalCount = totalCount,
                        TotalRevenue = totalRevenue,
                        AveragePrice = avgPrice
                    };
                })
                .OrderByDescending(x => x.TotalRevenue).ToList();

            return ApiResponse<List<MedicalServiceReportResult>>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Failed to generate medical services report from {FromDate} to {ToDate}", request.FromDate, request.ToDate);

            return ApiResponse<List<MedicalServiceReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }
}
