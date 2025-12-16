using mogaHMS.Domain.Contracts.Inventory.MaterialIssues;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IMaterialIssuePermissionService
    {
        //Task<ApiResponse<MaterialIssuePermissionToReturnResponse>> CreateAsync(MaterialIssuePermissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, MaterialIssuePermissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<MaterialIssuePermissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<MaterialIssuePermissionResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);

        // new 
        Task<ApiResponse<MaterialIssuePermissionToReturnResponse>> CreateAsyncV2(MaterialIssuePermissionRequest request, DailyRestriction? dailyRestriction = null, CancellationToken cancellationToken = default);

        Task<ApiResponse<MaterialIssuePermissionToReturnResponse>> CreateForManufacturingAsync(MaterialIssuePermissionRequest request, int manufacturingOrderId, CancellationToken cancellationToken = default);
    }
}
