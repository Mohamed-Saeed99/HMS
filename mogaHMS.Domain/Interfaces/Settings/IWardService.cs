using mogaHMS.Domain.Contracts.Settings;

namespace mogaHMS.Domain.Interfaces.HMS;

public interface IWardService
{
    Task<ApiResponse<PagedResponse<WardResponse>>> GetAllAsync(
        SearchRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<WardResponse>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> CreateAsync(
        WardRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> UpdateAsync(
        int id,
        WardRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}
