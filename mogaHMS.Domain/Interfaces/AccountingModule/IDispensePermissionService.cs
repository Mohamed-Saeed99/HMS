using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.AccountingModule.DispensePermission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingGuidance
{
    public interface IDispensePermissionService
    {
        Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(DispensePermissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<DispensePermissionResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
        Task<ApiResponse<DispensePermissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, DispensePermissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
