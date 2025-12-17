using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Entities;

namespace mogaHMS.Domain.Interfaces.Labs
{
    public interface ILabOrderService
    {
        Task<ApiResponse<PagedResponse<LabOrderResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<LabOrderDetailsResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<ApiResponse<LabOrderResponse>> CreateAsync(CreateLabOrderRequest request, CancellationToken cancellationToken);

        Task<ApiResponse<string>> CheckInAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<string>> AnalyseOrderAsync(int id, CancellationToken cancellationToken);

        Task<ApiResponse<string>> CancelAsync(int id, string? reason, CancellationToken cancellationToken);
        Task<ApiResponse<string>> AddOrUpdateResultAsync(AddLabResultRequest? request, int performedById , CancellationToken cancellationToken);

        Task<ApiResponse<string>> CompleteAsync(int id, CancellationToken cancellationToken);
    }
}
