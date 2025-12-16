using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.Inventory.ReceiptPermissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IReceiptPermissionService
    {
        Task<ApiResponse<string>> UpdateAsync(int id, ReceiptPermissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<ReceiptPermissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<ReceiptPermissionResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(ReceiptPermissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PartialDailyRestrictionResponse>> CreateWithoutRestrictionAsync(ReceiptPermissionRequest request,
        int? dailyRestrictionId = null, CancellationToken cancellationToken = default);

    }
}
