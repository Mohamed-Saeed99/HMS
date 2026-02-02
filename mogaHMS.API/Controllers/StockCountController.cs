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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById( int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetStockCountByIdAsync(id, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPost("execute")]
        public async Task<IActionResult> ExecuteStockCountAsync(InventoryStockCountRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.ExecuteStockCountAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
