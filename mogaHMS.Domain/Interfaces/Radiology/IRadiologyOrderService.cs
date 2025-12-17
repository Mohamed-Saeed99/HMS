using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Contracts.Radiology;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Radiology
{
    public interface IRadiologyOrderService
    {
        Task<ApiResponse<RadiologyOrderResponse>> CreateAsync(
            CreateRadiologyOrderRequest request,
            CancellationToken cancellationToken);

        Task<ApiResponse<string>> UpdateStatusAsync(
            int id,
            RadiologyStatus status,
            CancellationToken cancellationToken);

        Task<ApiResponse<string>> CancelAsync(
            int id,
            string? reason,
            CancellationToken cancellationToken);

        Task<ApiResponse<string>> CompleteAsync(
            int id,
            CancellationToken cancellationToken);

        Task<ApiResponse<PagedResponse<RadiologyOrderResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken);

        Task<ApiResponse<RadiologyOrderDetailsResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken);
    }

}
