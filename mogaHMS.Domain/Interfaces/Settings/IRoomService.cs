using mogaHMS.Domain.Contracts.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Settings
{
    public interface IRoomService
    {
        Task<ApiResponse<PagedResponse<RoomResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<RoomResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CreateAsync(
            RoomRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdateAsync(
            int id,
            RoomRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }

}
