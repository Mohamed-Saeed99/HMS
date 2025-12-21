using mogaHMS.Domain.Contracts.Settings;
namespace mogaHMS.Domain.Interfaces.Settings
{
    public interface IDoctorService
    {
        Task<ApiResponse<PagedResponse<DoctorsResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<DoctorsResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CreateAsync(
            DoctorRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdateAsync(
            int id,
            DoctorRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<DoctorFinancialSummaryResponse>> GetDoctorFinancialSummaryAsync(int doctorId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
    }
}
