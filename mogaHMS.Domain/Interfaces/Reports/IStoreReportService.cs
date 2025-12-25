using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports
{
    public interface IStoreReportService
    {
        Task<ApiResponse<List<StoreMovementResponse>>> GetStoreMovementsAsync(int storeId, GetStoresMovementsRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<MainGroupResult>>> GetItemsOrderLimitAsync(int storeId, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<StoreRateResponse>>> GetStoreRateAsync(int storeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    }
}
