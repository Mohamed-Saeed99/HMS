using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Admissions;
using mogaHMS.Domain.Interfaces.Admisson;
using mogaHMS.Domain.Wrappers;
using mogaHMS.Services.Services.AdmissionModule;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/admissions")]
public class AdmissionController : SecureApiController
{
    private readonly IAdmissionService _service;

    public AdmissionController(IAdmissionService service)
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
    public async Task<IActionResult> Create([FromBody] CreateAdmissionRequest request)
        => Ok(await _service.CreateAsync(request));

    [HttpPost("from-emergency")]
    public async Task<IActionResult> CreateFromEmergency(
        [FromBody] CreateAdmissionFromEmergencyRequest request)
        => Ok(await _service.CreateFromEmergencyAsync(request));


    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateAdmissionStatusRequest request)
        => Ok(await _service.UpdateStatusAsync(id, request));

    [HttpPut("{id:int}/assign-doctor")]
    public async Task<IActionResult> AssignDoctor(
        int id,
        [FromBody] AssignDoctorToAdmissionRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.AssignDoctorAsync(id, request, cancellationToken));
    }


    [HttpPost("{id:int}/services")]
    public async Task<IActionResult> AddService(
        int id,
        [FromBody] AddAdmissionServiceRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.AddServiceAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:int}/discharge")]
    public async Task<IActionResult> Discharge(
        int id,
        [FromBody] DischargeAdmissionRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.DischargeAsync(id, request, cancellationToken));
    }
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _service.GetSummaryAsync(cancellationToken);
        return Ok(result);
    }
}
