using mogaHMS.Domain.Contracts.Radiology;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Radiology
{
    public interface IRadiologyOrderService
    {
        Task<ApiResponse<string>> CreateAsync(CreateRadiologyOrderRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<RadiologyOrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<IReadOnlyList<RadiologyOrderResponse>>> GetByEncounterAsync(int encounterId, CancellationToken cancellationToken);
        Task<ApiResponse<string>> UpdateStatusAsync(int id, UpdateRadiologyOrderStatusRequest request, CancellationToken cancellationToken);
    }
}
