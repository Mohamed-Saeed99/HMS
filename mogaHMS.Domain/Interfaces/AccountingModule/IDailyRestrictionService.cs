using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingGuidance
{
    public interface IDailyRestrictionService
    {
        Task<string> GenerateRestrictionNumberAsync(CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CreateAsync(DailyRestrictionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, DailyRestrictionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<DailyRestrictionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<DailyRestrictionResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> PostRestrictionAsync(int id, CancellationToken cancellationToken = default);
    }
}
