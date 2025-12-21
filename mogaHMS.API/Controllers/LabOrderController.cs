using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Interfaces.Labs;
using mogaHMS.Domain.Wrappers;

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
    public async Task<IActionResult> Create([FromBody] CreateLabOrderRequest request,CancellationToken cancellationToken)
    {
        return Ok(await _service.CreateAsync(request, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchRequest request,CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id,CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByIdAsync(id, cancellationToken));
    }

    [HttpPut("{id:int}/check-in")]
    public async Task<IActionResult> UpdateStatus(int id, CancellationToken cancellationToken)
    {
        return Ok(await _service.CheckInAsync(
            id,
            cancellationToken));
    }

    [HttpPut("{id:int}/analyse")]
    public async Task<IActionResult> AnalyseOrderAsync( int id,CancellationToken cancellationToken)
    {
        return Ok(await _service.AnalyseOrderAsync(
            id,
            cancellationToken));
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id,[FromBody] CancelLabOrderRequest request,CancellationToken cancellationToken)
    {
        return Ok(await _service.CancelAsync(
            id,
            request.CancellationReason,
            cancellationToken));
    }

    [HttpPost("{id:int}/results")]
    public async Task<IActionResult> AddResult(int id, [FromForm] AddLabResultRequest request,CancellationToken cancellationToken)
    {
        return Ok(await _service.AddOrUpdateResultAsync(
            request,
            id,
            cancellationToken));
    }


    [HttpPut("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id,CancellationToken cancellationToken)
    {
        return Ok(await _service.CompleteAsync(id, cancellationToken));
    }
}
