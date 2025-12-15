using mogaHMS.Domain.Contracts.Admissions;

namespace mogaHMS.Domain.Interfaces.Admisson;

public interface IAdmissionService
{
    Task<ApiResponse<string>> CreateAsync( CreateAdmissionRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<PagedResponse<AdmissionResponse>>> GetAllAsync( SearchRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<AdmissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> UpdateStatusAsync(int admissionId, UpdateAdmissionStatusRequest request, CancellationToken cancellationToken = default);
}