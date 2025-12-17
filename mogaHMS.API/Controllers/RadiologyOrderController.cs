using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Contracts.Radiology;
using mogaHMS.Domain.Interfaces.Radiology;
using mogaHMS.Domain.Wrappers;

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

    // =========================
    // Create Radiology Order
    // =========================
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRadiologyOrderRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.CreateAsync(request, cancellationToken));
    }

    // =========================
    // Get All (Queue)
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] SearchRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(request, cancellationToken));
    }

    // =========================
    // Get By Id (Details)
    // =========================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByIdAsync(id, cancellationToken));
    }

    // =========================
    // Update Status
    // =========================
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateRadiologyStatusRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateStatusAsync(
            id,
            request.Status,
            cancellationToken));
    }

    // =========================
    // Cancel Order
    // =========================
    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(
        int id,
        [FromBody] CancelRadiologyOrderRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.CancelAsync(
            id,
            request.CancellationReason,
            cancellationToken));
    }

    // =========================
    // Complete Order
    // =========================
    [HttpPut("{id:int}/complete")]
    public async Task<IActionResult> Complete(
        int id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.CompleteAsync(id, cancellationToken));
    }
}
