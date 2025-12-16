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

        Task<ApiResponse<AppointmentResponse>> CreateAsync(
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

        Task<ApiResponse<AppointmentSummaryResponse>> GetSummaryAsync(
            CancellationToken cancellationToken = default);

        Task<ApiResponse<ClosedShiftResponse>> CloseShiftAsync(
            CancellationToken cancellationToken = default);

        Task<ApiResponse<IReadOnlyList<ShiftResponse>>> GetAllShiftsAsync(
            CancellationToken cancellationToken = default);

        Task<ApiResponse<ShiftResponse>> GetShiftByIdAsync(
            int id,
            CancellationToken cancellationToken = default);
    }

}
