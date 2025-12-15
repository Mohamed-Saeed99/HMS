using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Admissions;
using mogaHMS.Domain.Interfaces.Admisson;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/admissions")]
public class AdmissionController : ControllerBase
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
    public async Task<IActionResult> Create(CreateAdmissionRequest request)
        => Ok(await _service.CreateAsync(request));

    //[HttpPost("from-emergency")]
    //public async Task<IActionResult> CreateFromEmergency(CreateAdmissionFromEmergencyRequest request)
    //    => Ok(await _service.CreateFromEmergencyAsync(request));

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateAdmissionStatusRequest request)
        => Ok(await _service.UpdateStatusAsync(id, request));
}

