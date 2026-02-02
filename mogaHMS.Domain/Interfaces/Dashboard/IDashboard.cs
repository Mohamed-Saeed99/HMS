using mogaHMS.Domain.Contracts.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Dashboard
{
    public interface IDashboardService
    {
        Task<ApiResponse<DashboardMetricsResponse>> GetDashboardMetricsAsync(
            string? month,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<Dictionary<string, int>>>
            GetAppointmentCountsByMedicalServiceAsync(string? month ,
                CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<TopDoctorMetric>>>
            GetTopDoctorsForMonthAsync(
                string? month,
                CancellationToken cancellationToken = default);

        Task<ApiResponse<DashboardOverviewResponse>>
            GetDashboardOverviewAsync(
                string? month,
                CancellationToken cancellationToken = default);
    }
}
