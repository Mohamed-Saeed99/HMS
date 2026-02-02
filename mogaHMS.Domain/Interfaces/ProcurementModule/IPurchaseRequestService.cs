using mogaHMS.Domain.Contracts.ProcurementModule.PurchaseRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.ProcurementModule
{
    public interface IPurchaseRequestService
    {
        Task<ApiResponse<PurchaseRequestResponse>> CreatePurchaseRequestAsync(PurchaseRequestRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdatePurchaseRequestStatusAsync(int requestId, PurchaseStatus status);
        Task<ApiResponse<string>> DeletePurchaseRequestAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdatePurchaseRequestAsync(int id, PurchaseRequestRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PurchaseRequestResponse>> GetPurchaseRequestByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<PurchaseRequestResponse>>> GetAllPurchaseRequestsAsync(SearchRequest search, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> ApprovePurchaseRequestAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<IReadOnlyList<PurchaseRequestResponse>>> GetAllApprovedAsync(CancellationToken cancellationToken = default);
    }
}
