using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Appointments;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentController : SecureApiController
{
    private readonly IAppointmentService _service;

    public AppointmentController(IAppointmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchRequest request)
        => Ok(await _service.GetAllAsync(request));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create(CreateAppointmentRequest request)
        => Ok(await _service.CreateAsync(request));

    [HttpPut]
    public async Task<IActionResult> Update(int id ,UpdateAppointmentRequest request)
    => Ok(await _service.UpdateAsync(id ,request));

    [HttpPost("{id:int}/check-in")]
    public async Task<IActionResult> CheckIn(int id)
        => Ok(await _service.CheckInAsync(id));

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
        => Ok(await _service.CompleteAsync(id));

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromQuery] string? reason)
        => Ok(await _service.CancelAsync(id, reason));

    [HttpGet("summary")]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _service.GetSummaryAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost("close-shift")]
    public async Task<IActionResult> CloseShift(CancellationToken cancellationToken)
    {
        var result = await _service.CloseShiftAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("all-shifts")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllShiftsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("shift-{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetShiftByIdAsync(id, cancellationToken);
        return Ok(result);
    }
}

