using mogaHMS.Domain.Contracts.AccountingModule.Treasury;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingGuidance
{
    public interface ITreasuryService
    {
        Task<ApiResponse<string>> CreateTreasuryAsync(TreasuryRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateTreasuryAsync(int id, TreasuryRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<TreasuryResponse>> GetTreasuryByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<TreasuryResponse>>> GetTreasuriesAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteTreasuryAsync(int id, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> EnableTreasuryMovementAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DisableTreasuryMovementAsync(int id, DateTime closeInDate, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<TreasuryMovementResponse>>> GetAllMovementsAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<List<TreasuryMovementResponse>>> GetEnabledTreasuriesMovementsAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<List<TreasuryMovementResponse>>> GetDisabledTreasuriesMovementsAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<TreasuryMovementResponse>> GetTreasuryMovementByIdAsyncV1(int id, CancellationToken cancellationToken = default);
        // Task<ApiResponse<TreasuryMovementDetailsResponse>> GetTreasuryMovementByIdAsyncV2(int id, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> ReDisableTreasuryMovementAsync(int id, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> AssignTreasuryToStaffAsync(int staffId, int treasuryId, CancellationToken cancellationToken);
        Task<ApiResponse<TreasuryTransactionResponse>> GetTreasuryTransactionsAsync(int treasuryId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    }
}
