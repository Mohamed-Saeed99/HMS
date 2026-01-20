using mogaHMS.Domain.Contracts.Emergency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Emergency;

public interface IEmergencyService
{
    Task<ApiResponse<string>> CreateAsync(
        EmergencyVisitCreateDto request,
        CancellationToken cancellationToken);

    Task<ApiResponse<string>> AddTriageAsync(
        int emergencyId,
        EmergencyTriageDto request,
        CancellationToken cancellationToken);

    Task<ApiResponse<string>> AssignDoctorAsync(
        int emergencyId,
        EmergencyAssignDoctor request,
        CancellationToken cancellationToken);

    Task<ApiResponse<string>> UpdateStatusAsync(
        int emergencyId,
        UpdateEmergencyStatusRequest request,
        CancellationToken cancellationToken);

    Task<ApiResponse<EmergencyVisitResponseDto>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<ApiResponse<PagedResponse<EmergencyVisitResponseDto>>> GetActiveAsync(
    SearchRequest request,
    CancellationToken cancellationToken);

    Task<ApiResponse<EmergencySummaryResponse>> GetEmergencySummaryAsync(
        CancellationToken cancellationToken = default);
}
