using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.HR.Attendance;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.HR_Module;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController(IAttendanceService attendanceService) : SecureApiController
    {
        private readonly IAttendanceService _attendanceService = attendanceService;

        [HttpPost("import-csv")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportCsv(IFormFile file, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.ImportCsvAsync(file, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        //[HttpPost("import-excel")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> ImportExcel(IFormFile file, CancellationToken cancellationToken)
        //{
        //    var result = await _attendanceService.ImportExcelAsync(file, cancellationToken);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}

        // ✅ عرض بيانات ملف Excel في وضع المعاينة (Preview)
        [HttpPost("preview-excel")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PreviewExcel([FromForm] CreateAttendanceRequest model, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.PreviewExcelAsync(model.File, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // ✅ حفظ البيانات المعدلة بعد المعاينة
        [HttpPost("save-imported")]
        public async Task<IActionResult> SaveImportedAttendances([FromBody] List<AttendanceImportPreviewDto> attendances, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.SaveAttendancesAsync(attendances, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> EditAttendance(int id, [FromBody] EditAttendanceRequest request, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.EditAttendanceAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("approve")]
        public async Task<IActionResult> ApproveAttendance([FromBody] List<int> attendanceIds, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.ApproveAttendanceAsync(attendanceIds, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllAttendance([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.GetAllAsync(searchRequest, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("salaries")]
        public async Task<IActionResult> GetAllAttendanceSalaries([FromBody] PagingFilterModel filter, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.GetAllAttendanceSalariesAsync(filter, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("salaries/add")]
        public async Task<IActionResult> AddAttendanceSalaries([FromBody] List<AttendanceSalary> model, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.AddAttendaceSalariesAsync(model, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id, CancellationToken cancellationToken)
        {
            var result = await _attendanceService.DeleteAttendanceAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


    }
}
