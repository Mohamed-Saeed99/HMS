using Microsoft.AspNetCore.Http;
using mogaHMS.Domain.Contracts.HR.Attendance;
using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.HR_Module
{
    public interface IAttendanceService
    {
        Task<ApiResponse<string>> ImportCsvAsync(IFormFile file, CancellationToken cancellationToken = default);

        //Task<ApiResponse<string>> ImportExcelAsync(IFormFile file, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<AttendanceImportPreviewDto>>> PreviewExcelAsync(IFormFile file, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> SaveAttendancesAsync(List<AttendanceImportPreviewDto> attendances, CancellationToken cancellationToken = default);


        Task<ApiResponse<string>> ApproveAttendanceAsync(List<int> attendanceIds, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> EditAttendanceAsync(int id, EditAttendanceRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<PagedResponse<AttendanceListResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);


        Task<ApiResponse<DataTable>> GetAllAttendanceSalariesAsync(PagingFilterModel filter, CancellationToken cancellationToken = default);


        Task<ApiResponse<string>> AddAttendaceSalariesAsync(List<AttendanceSalary> model, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> DeleteAttendanceAsync(int id, CancellationToken cancellationToken = default);



    }
}
