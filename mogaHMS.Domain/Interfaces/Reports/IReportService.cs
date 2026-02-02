using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports;

public interface IReportService
{
    Task<ApiResponse<List<MedicalServiceReportResult>>> GetMedicalServicesReportAsync(GetMedicalServicesReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<ServicesByDepartmentReportResult>>> GetServicesByDepartmentReportAsync(GetServicesByDepartmentReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PatientsStatisticsReportResult>> GetPatientsNewAndReturningReportAsync(GetPatientsReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<TrendsReportResponse>> GetTrendsReportAsync(GetTrendsReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PerformanceReportResponse>> GetPerformanceReportAsync(GetPerformanceReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ExecutiveReportResponse>> GetExecutiveReportAsync(GetExecutiveReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<HospitalInsightResponse>> GetHospitalInsightsAsync(CancellationToken cancellationToken = default);
}
