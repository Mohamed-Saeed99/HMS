using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Inventory.DisbursementRequest;
using mogaHMS.Domain.Enums;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisbursementRequestController(IDisbursementRequestService disbursementRequestService) : SecureApiController
    {
        private readonly IDisbursementRequestService _disbursementRequestService = disbursementRequestService;

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] DisbursementRequestRequest request, CancellationToken cancellationToken)
        {
            var result = await _disbursementRequestService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [AllowAnonymous]
        [HttpGet("{id}/approve")]
        public async Task<IActionResult> ApproveDisbursementRequestByEmail(int id)
        {
            var result = await _disbursementRequestService.UpdatePurchaseRequestStatusAsync(id, PurchaseStatus.Approved);


            return Content("Disbursement Request approved successfully!");
        }

        [AllowAnonymous]
        [HttpGet("{id}/reject")]
        public async Task<IActionResult> RejectDisbursementByEmail(int id)
        {
            var result = await _disbursementRequestService.UpdatePurchaseRequestStatusAsync(id, PurchaseStatus.Rejected);


            return Content("Disbursement Request rejected successfully!");
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DisbursementRequestRequest request, CancellationToken cancellationToken)
        {
            var result = await _disbursementRequestService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var result = await _disbursementRequestService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var result = await _disbursementRequestService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _disbursementRequestService.GetAllAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveAsync(int id, CancellationToken cancellationToken)
        {
            var result = await _disbursementRequestService.ApproveDisbursementRequestAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("approved")]
        public async Task<IActionResult> GetAllApprovedAsync([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _disbursementRequestService.GetAllApprovedAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
