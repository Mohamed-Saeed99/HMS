using mogaHMS.Domain.Contracts.Inventory.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IMainGroupService
    {
        Task<ApiResponse<string>> CreateMainGroupAsync(MainGroupRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateMainGroupAsync(int id, MainGroupRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteMainGroupAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<MainGroupResponse>> GetMainGroupByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<IReadOnlyList<MainGroupResponse>>> GetAllMainGroupsAsync(SearchRequest request, CancellationToken cancellationToken = default);
    }
}
