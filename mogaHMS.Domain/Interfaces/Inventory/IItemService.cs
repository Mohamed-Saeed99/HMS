using mogaHMS.Domain.Contracts.Inventory.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IItemService
    {
        Task<ApiResponse<string>> CreateItemAsync(ItemRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateItemAsync(int id, ItemRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteItemAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<ItemResponse>> GetItemByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<ItemResponse>>> GetAllItemsAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<ItemStoreBalanceResponse>> GetItemStoreBalanceAsync(int itemId, int storeId, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> AddItemOpeningBalance(int id, ItemOpeningBalanceRequest request, CancellationToken cancellationToken = default);
    }
}
