using mogaHMS.Domain.Contracts.Labs;

namespace mogaHMS.Domain.Interfaces.Labs
{
    public interface ILabOrderService
    {
        Task<ApiResponse<string>> CreateAsync(
            CreateLabOrderRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<LabOrderResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<LabOrderResponse>>> GetByEncounterAsync(
            int encounterId,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdateStatusAsync(
            int labOrderId,
            UpdateLabOrderStatusRequest request,
            CancellationToken cancellationToken = default);
    }
}
