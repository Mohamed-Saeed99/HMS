using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.HMS;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WardsController : SecureApiController
{
    private readonly IWardService _wardService;

    public WardsController(IWardService wardService)
    {
        _wardService = wardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] SearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _wardService.GetAllAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _wardService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] WardRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _wardService.CreateAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] WardRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _wardService.UpdateAsync(id, request, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _wardService.DeleteAsync(id, cancellationToken);
        return Ok(result);
    }
}
