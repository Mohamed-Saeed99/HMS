using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Inventory.Stores;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Services.Services.InventoryModule;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockCountController : ControllerBase
    {
        private readonly IInventoryCountService _service;

        public StockCountController(IInventoryCountService service)
        {
            _service = service;
        }

        [HttpGet("stock-sheet")]
        public async Task<IActionResult> GetStockSheet([FromQuery] int storeId, CancellationToken cancellationToken)
        {
            var result = await _service.GetStockSheetAsync(storeId, cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStockCounts( CancellationToken cancellationToken)
        {
            var result = await _service.GetAllStockCountsAsync(cancellationToken);

            return Ok(result);
        }

        [HttpPost("{inventoryCountId}/approve")]
        public async Task<IActionResult> ApproveStockCount( int inventoryCountId, CancellationToken cancellationToken)
        {
            var result = await _service.ExecuteStockCountAsync(inventoryCountId, cancellationToken);

            return Ok(result);
        }
    }
}
