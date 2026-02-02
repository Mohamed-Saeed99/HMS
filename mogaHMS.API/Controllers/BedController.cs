using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BedsController : SecureApiController
{
    private readonly IBedService _bedService;

    public BedsController(IBedService bedService)
    {
        _bedService = bedService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] SearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _bedService.GetAllAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _bedService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpGet("by-room/{roomId:int}")]
    public async Task<IActionResult> GetByRoom(
        int roomId,
        CancellationToken cancellationToken)
    {
        var result = await _bedService.GetByRoomAsync(roomId, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] BedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _bedService.CreateAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] BedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _bedService.UpdateAsync(id, request, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _bedService.DeleteAsync(id, cancellationToken);
        return Ok(result);
    }
}