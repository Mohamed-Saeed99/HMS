using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.AccountingModule.DebitNotice;
using mogaHMS.Domain.Interfaces.AccountingModule;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebitNotificationController(IDebitNoticeService debitNoticeService) : SecureApiController
    {
        private readonly IDebitNoticeService _debitNoticeService = debitNoticeService;

        [HttpPost("")]
        public async Task<IActionResult> Create([FromBody] DebitNoticeRequest request, CancellationToken cancellationToken)
        {
            var result = await _debitNoticeService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAll([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
        {
            var result = await _debitNoticeService.GetAllAsync(searchRequest, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _debitNoticeService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DebitNoticeRequest request, CancellationToken cancellationToken)
        {
            var result = await _debitNoticeService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _debitNoticeService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
