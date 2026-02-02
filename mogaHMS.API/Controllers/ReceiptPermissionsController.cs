using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Inventory.ReceiptPermissions;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptPermissionsController(IReceiptPermissionService receiptPermissionService) : SecureApiController
    {
        private readonly IReceiptPermissionService _receiptPermissionService = receiptPermissionService;

        [HttpPost]
        public async Task<IActionResult> CreateReceiptPermission([FromBody] ReceiptPermissionRequest request, CancellationToken cancellationToken)
        {
            var result = await _receiptPermissionService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReceiptPermission(int id, CancellationToken cancellationToken)
        {
            var result = await _receiptPermissionService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReceiptPermissions([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _receiptPermissionService.GetAllAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReceiptPermissionById(int id, CancellationToken cancellationToken)
        {
            var result = await _receiptPermissionService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReceiptPermission(int id, [FromBody] ReceiptPermissionRequest request, CancellationToken cancellationToken)
        {
            var result = await _receiptPermissionService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }
    }

}
