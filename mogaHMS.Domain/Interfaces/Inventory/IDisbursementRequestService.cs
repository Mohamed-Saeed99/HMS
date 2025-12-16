using mogaHMS.Domain.Contracts.Inventory.DisbursementRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IDisbursementRequestService
    {
        Task<ApiResponse<DisbursementToReturnResponse>> CreateAsync(DisbursementRequestRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdatePurchaseRequestStatusAsync(int requestId, PurchaseStatus status);
        Task<ApiResponse<string>> UpdateAsync(int id, DisbursementRequestRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<DisbursementRequestResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<DisbursementRequestResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> ApproveDisbursementRequestAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<DisbursementRequestResponse>>> GetAllApprovedAsync(SearchRequest request, CancellationToken cancellationToken = default);
    }
}
