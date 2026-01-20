using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Emergency;
using mogaHMS.Domain.Interfaces.Emergency;
using mogaHMS.Domain.Wrappers;
using mogaHMS.Services.Services.EmergencyModule;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/emergency")]
public class EmergencyController : SecureApiController
{
    private readonly IEmergencyService _service;

    public EmergencyController(IEmergencyService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        EmergencyVisitCreateDto request,
        CancellationToken cancellationToken)
        => Ok(await _service.CreateAsync(request, cancellationToken));

    [HttpPost("{id:int}/triage")]
    public async Task<IActionResult> AddTriage(
        int id,
        EmergencyTriageDto request,
        CancellationToken cancellationToken)
        => Ok(await _service.AddTriageAsync(id, request, cancellationToken));

    [HttpPost("{id:int}/assign-doctor")]
    public async Task<IActionResult> AssignDoctor(
        int id,
        EmergencyAssignDoctor request,
        CancellationToken cancellationToken)
        => Ok(await _service.AssignDoctorAsync(id, request, cancellationToken));

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateEmergencyStatusRequest request,
        CancellationToken cancellationToken)
        => Ok(await _service.UpdateStatusAsync(id, request, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
        => Ok(await _service.GetByIdAsync(id, cancellationToken));

    [HttpGet("active")]
    public async Task<IActionResult> GetActive([FromQuery] SearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.GetActiveAsync(request, cancellationToken);
        return Ok(result);
    }



    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _service.GetEmergencySummaryAsync(cancellationToken);
        return Ok(result);
    }
}

