using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Interfaces.Dashboard;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : SecureApiController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("overview")]
    public async Task<IActionResult> GetDashboardOverview(
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService
            .GetDashboardOverviewAsync(month, cancellationToken);

        return Ok(result);
    }

    [HttpGet("metrics")]
    public async Task<IActionResult> GetDashboardMetrics(
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService
            .GetDashboardMetricsAsync(month, cancellationToken);

        return Ok(result);
    }

    [HttpGet("top-doctors")]
    public async Task<IActionResult> GetTopDoctors(
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService
            .GetTopDoctorsForMonthAsync(month, cancellationToken);

        return Ok(result);
    }

    [HttpGet("appointments-by-service")]
    public async Task<IActionResult> GetAppointmentsByService(
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService
            .GetAppointmentCountsByMedicalServiceAsync(month, cancellationToken);

        return Ok(result);
    }
}
