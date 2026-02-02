using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.ProcurementModule.PurchaseRequest;
using mogaHMS.Domain.Enums;
using mogaHMS.Domain.Interfaces.ProcurementModule;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseRequestsController(IPurchaseRequestService purchaseRequestService) : SecureApiController
    {
        private readonly IPurchaseRequestService _purchaseRequestService = purchaseRequestService;

        [HttpPost]
        public async Task<IActionResult> CreatePurchaseRequest([FromBody] PurchaseRequestRequest request, CancellationToken cancellationToken)
        {
            var result = await _purchaseRequestService.CreatePurchaseRequestAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
        //[AllowAnonymous]
        //[HttpPost("{id}/approve")]
        //public async Task<IActionResult> ApprovePurchaseRequest(int id)
        //{
        //    var result = await _purchaseRequestService.ApprovePurchaseRequestAsync(id);
        //    return Ok(result);
        //}
        [AllowAnonymous]
        [HttpGet("{id}/approve")]
        public async Task<IActionResult> ApprovePurchaseRequestByEmail(int id)
        {
            var result = await _purchaseRequestService.ApprovePurchaseRequestAsync(id);


            return Content("Purchase Request approved successfully!");
        }

        [AllowAnonymous]
        [HttpGet("{id}/reject")]
        public async Task<IActionResult> RejectPurchaseByEmail(int id)
        {
            var result = await _purchaseRequestService.UpdatePurchaseRequestStatusAsync(id, PurchaseStatus.Rejected);

            return Content("Purchase Request rejected successfully!");
        }






        //[HttpPost("{id}/reject")]
        //public async Task<IActionResult> RejectPurchase(int id)
        //{
        //    var result = await _purchaseRequestService.UpdatePurchaseRequestStatusAsync(id, PurchaseStatus.Rejected);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}


        [HttpGet]
        public async Task<IActionResult> GetAllPurchaseRequests([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _purchaseRequestService.GetAllPurchaseRequestsAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPurchaseRequestById(int id, CancellationToken cancellationToken)
        {
            var result = await _purchaseRequestService.GetPurchaseRequestByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePurchaseRequest(int id, [FromBody] PurchaseRequestRequest request, CancellationToken cancellationToken)
        {
            var result = await _purchaseRequestService.UpdatePurchaseRequestAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePurchaseRequest(int id, CancellationToken cancellationToken)
        {
            var result = await _purchaseRequestService.DeletePurchaseRequestAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApprovePurchaseRequest(int id, CancellationToken cancellationToken)
        {
            var result = await _purchaseRequestService.ApprovePurchaseRequestAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("approved")]
        public async Task<IActionResult> GetApprovedPurchaseRequests(CancellationToken cancellationToken)
        {
            var result = await _purchaseRequestService.GetAllApprovedAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


    }

}
