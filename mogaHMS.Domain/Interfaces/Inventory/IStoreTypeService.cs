using mogaHMS.Domain.Contracts.Inventory.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IStoreTypeService
    {
        Task<ApiResponse<string>> CreateAsync(StoreTypeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, StoreTypeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<StoreTypeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<IReadOnlyList<StoreTypeResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
    }
}
