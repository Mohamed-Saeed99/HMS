using mogaHMS.Domain.Contracts.Patients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Patients;

public interface IPatientService
{
    Task<ApiResponse<PagedResponse<PatientListResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<PatientDetailsResponse>> GetByIdAsync( int id, CancellationToken cancellationToken = default);

    Task<ApiResponse<PatientSummaryResponse>> GetPatientsSummaryAsync( CancellationToken cancellationToken = default);

    Task<ApiResponse<PatientByPhoneResponse>> GetByPhoneAsync(string phone,CancellationToken cancellationToken = default);

    Task<ApiResponse<PatientMedicalTimelineResponse>> GetPatientMedicalTimelineAsync(int patientId, CancellationToken cancellationToken = default);
}

