using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.AccountingModule.SupplyReceipt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingGuidance
{
    public interface ISupplyReceiptService
    {
        Task<ApiResponse<PartialDailyRestrictionResponse>> CreateSupplyReceiptAsync(SupplyReceiptRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<SupplyReceiptResponse>> GetSupplyReceiptByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateSupplyReceiptAsync(int id, SupplyReceiptRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteSupplyReceiptAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<SupplyReceiptResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
    }
}
