using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Radiology;
using mogaHMS.Domain.Interfaces.Radiology;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/radiology-orders")]
public class RadiologyOrderController : ControllerBase
{
    private readonly IRadiologyOrderService _service;

    public RadiologyOrderController(IRadiologyOrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRadiologyOrderRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.CreateAsync(request, cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByIdAsync(id, cancellationToken));
    }

    [HttpGet("by-encounter/{encounterId:int}")]
    public async Task<IActionResult> GetByEncounter(
        int encounterId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByEncounterAsync(encounterId, cancellationToken));
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateRadiologyOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateStatusAsync(id, request, cancellationToken));
    }
}
