using mogaHMS.Domain.Contracts.AccountingModule.CostCenterTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingGuidance
{
    public interface ICostCenterTreeService
    {
        Task<ApiResponse<List<CostCenterTreeResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<CostCenterTreeResponse>> GetByIdAsync(int costCenterId, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<CostCenterTreeResponse>>> GetHierarchicalAsync(string? searchText = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<CostCenterTreeResponse>> CreateAsync(CostCenterTreeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<CostCenterTreeResponse>> UpdateAsync(int costCenterId, CostCenterTreeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int costCenterId, CancellationToken cancellationToken = default);
        // Helpers
        Task<ApiResponse<string>> GenerateCostCenterNumberAsync(int? parentCostCenterId, CancellationToken cancellationToken = default);
    }
}
