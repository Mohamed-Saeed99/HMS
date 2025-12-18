using mogaHMS.Domain.Contracts.Radiology;

namespace mogaHMS.Domain.Interfaces.Radiology
{
    public interface IRadiologyOrderService
    {
        Task<ApiResponse<PagedResponse<RadiologyOrderResponse>>> GetAllAsync( SearchRequest request, CancellationToken cancellationToken);

        Task<ApiResponse<RadiologyOrderDetailsResponse>> GetByIdAsync( int id,CancellationToken cancellationToken);

        Task<ApiResponse<RadiologyOrderResponse>> CreateAsync(CreateRadiologyOrderRequest request, CancellationToken cancellationToken);

        Task<ApiResponse<string>> CheckInAsync(int id, CancellationToken cancellationToken);

        Task<ApiResponse<string>> AnalyseOrderAsync(int id, CancellationToken cancellationToken);

        Task<ApiResponse<string>> AddOrUpdateResultAsync(AddRadiologyResultRequest? request, int performedById, CancellationToken cancellationToken);

        Task<ApiResponse<string>> CancelAsync( int id,string? reason, CancellationToken cancellationToken);

        Task<ApiResponse<string>> CompleteAsync(int id,CancellationToken cancellationToken);

    }
}
