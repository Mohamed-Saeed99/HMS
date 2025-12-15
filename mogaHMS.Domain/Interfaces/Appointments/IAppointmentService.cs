using mogaHMS.Domain.Contracts.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Appointments
{
    public interface IAppointmentService
    {
        Task<ApiResponse<PagedResponse<AppointmentResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<AppointmentResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CreateAsync(
            CreateAppointmentRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CheckInAsync(
            int appointmentId,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CompleteAsync(
            int appointmentId,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> CancelAsync(
            int appointmentId,
            string? reason,
            CancellationToken cancellationToken = default);
    }

}
