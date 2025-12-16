using mogaHMS.Domain.Contracts.Inventory.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IStoreService
    {
        Task<ApiResponse<string>> CreateStoreAsync(StoreRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateStoreAsync(int id, StoreRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteStoreAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<StoreResponse>> GetStoreByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<IReadOnlyList<StoreResponse>>> GetAllStoresAsync(SearchRequest request, CancellationToken cancellationToken = default);
    }
}
