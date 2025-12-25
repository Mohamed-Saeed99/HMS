using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.Reports;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("medical-services")]
        public async Task<ActionResult<ApiResponse<List<MedicalServiceReportResult>>>>
            GetMedicalServicesReport(
                [FromQuery] GetMedicalServicesReportRequest request,
                CancellationToken cancellationToken)
        {
            var result = await _reportService
                .GetMedicalServicesReportAsync(request, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
