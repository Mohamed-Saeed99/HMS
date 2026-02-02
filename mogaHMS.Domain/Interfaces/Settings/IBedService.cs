using mogaHMS.Domain.Contracts.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Settings
{
    public interface IBedService
    {
        Task<ApiResponse<PagedResponse<BedResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<BedResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<BedResponse>>> GetByRoomAsync(
            int roomId,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CreateAsync(
            BedRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdateAsync(
            int id,
            BedRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
