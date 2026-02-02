using mogaHMS.Domain.Contracts.ProcurementModule.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.ProcurementModule
{
    public interface IPurchaseOrderService
    {
        Task<ApiResponse<PurchaseOrderResponse>> CreateAsync(PurchaseOrderRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, PurchaseOrderRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PurchaseOrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<PurchaseOrderResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
