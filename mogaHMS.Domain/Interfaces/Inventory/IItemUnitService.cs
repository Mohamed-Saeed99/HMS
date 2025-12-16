using mogaHMS.Domain.Contracts.Inventory.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IItemUnitService
    {
        Task<ApiResponse<string>> CreateItemUnitAsync(ItemUnitRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateItemUnitAsync(int id, ItemUnitRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteItemUnitAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<ItemUnitResponse>> GetItemUnitByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<IReadOnlyList<ItemUnitResponse>>> GetAllItemUnitsAsync(SearchRequest request, CancellationToken cancellationToken = default);
    }
}
