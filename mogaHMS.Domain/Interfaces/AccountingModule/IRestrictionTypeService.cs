using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingGuidance
{
    public interface IRestrictionTypeService
    {
        Task<ApiResponse<string>> CreateAsync(RestrictionTypeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, RestrictionTypeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<RestrictionTypeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<RestrictionTypeResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
    }
}
