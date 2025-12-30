using mogaHMS.Domain.Contracts.Inventory.Stores;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IInventoryCountService
    {
        Task<ApiResponse<string>> ExecuteStockCountAsync(int inventoryCountId, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<StockSheetItemResponse>>> GetStockSheetAsync(int storeId, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<InventoryCountResponse>>> GetAllStockCountsAsync(CancellationToken cancellationToken = default);
    }
}
