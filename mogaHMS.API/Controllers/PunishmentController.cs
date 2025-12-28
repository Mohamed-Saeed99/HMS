using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.HR.Punishment;
using mogaHMS.Domain.Interfaces.HR_Module;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PunishmentController(IPunishmentService punishmentService) : SecureApiController
    {
        private readonly IPunishmentService _punishmentService = punishmentService;

        [HttpPost]
        public async Task<IActionResult> CreatePunishment([FromForm] PunishmentRequest request, CancellationToken cancellationToken)
        {
            var result = await _punishmentService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePunishment(int id, [FromForm] PunishmentRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _punishmentService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPunishmentById(int id, CancellationToken cancellationToken)
        {
            var result = await _punishmentService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPunishments([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _punishmentService.GetAllAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePunishment(int id, CancellationToken cancellationToken)
        {
            var result = await _punishmentService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
