using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.Settings;

namespace mogaHMS.API.Controllers
{
    [ApiController]
    [Route("api/settings")]
    public class SettingsController : SecureApiController
    {
        private readonly ISettingsService _service;

        public SettingsController(ISettingsService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
            => Ok(await _service.GetAsync(cancellationToken));

        [HttpPost]
        public async Task<IActionResult> Save(
            [FromBody] SystemConfigurationDTO request,
            CancellationToken cancellationToken)
            => Ok(await _service.SaveAsync(request, cancellationToken));
    }
}
