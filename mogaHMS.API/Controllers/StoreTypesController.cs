using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Inventory.Stores;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreTypesController(IStoreTypeService storeTypeService) : SecureApiController
    {
        private readonly IStoreTypeService _storeTypeService = storeTypeService;

        [HttpGet]
        public async Task<IActionResult> GetAllStoreTypes([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _storeTypeService.GetAllAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStoreTypeById(int id, CancellationToken cancellationToken)
        {
            var result = await _storeTypeService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStoreType([FromBody] StoreTypeRequest request, CancellationToken cancellationToken)
        {
            var result = await _storeTypeService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStoreType(int id, [FromBody] StoreTypeRequest request, CancellationToken cancellationToken)
        {
            var result = await _storeTypeService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStoreType(int id, CancellationToken cancellationToken)
        {
            var result = await _storeTypeService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }
    }
}
