using mogaHMS.Domain.Contracts.Admissions;

namespace mogaHMS.Domain.Interfaces.Admisson;

public interface IAdmissionService
{
    Task<ApiResponse<string>> CreateAsync(
        CreateAdmissionRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> CreateFromEmergencyAsync(
        CreateAdmissionFromEmergencyRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<PagedResponse<AdmissionResponse>>> GetAllAsync(
        SearchRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<AdmissionResponse>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> UpdateStatusAsync(
        int admissionId,
        UpdateAdmissionStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> AssignDoctorAsync(int admissionId,
        AssignDoctorToAdmissionRequest request,
        CancellationToken cancellationToken = default);
    
    Task<ApiResponse<string>> AddServiceAsync(int admissionId,
        AddAdmissionServiceRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> DischargeAsync(int admissionId,
        DischargeAdmissionRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<AdmissionSummaryResponse>> GetSummaryAsync(
    CancellationToken cancellationToken = default);
}
