using mogaHMS.Domain.Contracts.Settings;

namespace mogaHMS.Domain.Interfaces.Settings
{
    public interface IMedicalService
    {
        Task<ApiResponse<PagedResponse<MedicalServiceResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<MedicalServiceResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CreateAsync(
            MedicalServiceRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdateAsync(
            int id,
            MedicalServiceRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
