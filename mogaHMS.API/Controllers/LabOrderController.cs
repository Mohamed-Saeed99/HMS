using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Interfaces.Labs;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/lab-orders")]
public class LabOrderController : ControllerBase
{
    private readonly ILabOrderService _service;

    public LabOrderController(ILabOrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateLabOrderRequest request)
        => Ok(await _service.CreateAsync(request));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpGet("by-encounter/{encounterId:int}")]
    public async Task<IActionResult> ByEncounter(int encounterId)
        => Ok(await _service.GetByEncounterAsync(encounterId));

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateLabOrderStatusRequest request)
        => Ok(await _service.UpdateStatusAsync(id, request));
}
