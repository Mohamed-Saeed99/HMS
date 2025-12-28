using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Inventory.Items;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController(IItemService itemService) : SecureApiController
    {
        private readonly IItemService _itemService = itemService;

        [HttpPost]
        public async Task<IActionResult> CreateItem([FromBody] ItemRequest request, CancellationToken cancellationToken)
        {
            var result = await _itemService.CreateItemAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllItems([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _itemService.GetAllItemsAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id:int}")]

        public async Task<IActionResult> GetItemById(int id, CancellationToken cancellationToken)
        {
            var result = await _itemService.GetItemByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] ItemRequest request, CancellationToken cancellationToken)
        {
            var result = await _itemService.UpdateItemAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteItem(int id, CancellationToken cancellationToken)
        {
            var result = await _itemService.DeleteItemAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost("{id:int}/opening-balance")]
        public async Task<IActionResult> SetOpeningBalance(int id, [FromBody] ItemOpeningBalanceRequest request, CancellationToken cancellationToken)
        {
            var result = await _itemService.AddItemOpeningBalance(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("GetItemStoreBalance")]
        public async Task<IActionResult> GetItemStoreBalance(int itemId, int storeId)
        {
            var result = await _itemService.GetItemStoreBalanceAsync(itemId, storeId);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
    }
}
