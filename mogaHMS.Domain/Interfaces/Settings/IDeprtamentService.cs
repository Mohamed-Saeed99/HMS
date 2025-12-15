using mogaHMS.Domain.Contracts.Settings;
namespace mogaHMS.Domain.Interfaces.Settings
{
    public interface IDepartmentService
    {
        Task<ApiResponse<PagedResponse<DepartmentResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<DepartmentResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CreateAsync(
            CreateDepartmentRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdateAsync(
            int id,
            CreateDepartmentRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
