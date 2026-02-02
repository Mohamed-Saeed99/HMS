using mogaHMS.Domain.Contracts.HR.Punishment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.HR_Module
{
    public interface IPunishmentService
    {
        Task<ApiResponse<string>> CreateAsync(PunishmentRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, PunishmentRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PunishmentResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<PunishmentResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);

    }
}
