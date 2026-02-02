using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.HR.Attendance;
using mogaHMS.Domain.Interfaces.HR_Module;
using mogaHMS.Services.Specifications;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;

namespace mogaHMS.Services.Services.HR_Module
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AttendanceService> _logger;
        private readonly ISQLHelper _sQLHelper;

        public AttendanceService(
            IUnitOfWork unitOfWork,
            ILogger<AttendanceService> logger,
            ISQLHelper sQLHelper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _sQLHelper = sQLHelper;
        }

        #region Import CSV
        public async Task<ApiResponse<string>> ImportCsvAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                return ApiResponse<string>.Failure(new ErrorModel("لم يتم رفع الملف، يرجى اختيار ملف صالح.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                int extractedMonth = DateTime.Now.Month;
                int extractedYear = DateTime.Now.Year;

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    TrimOptions = TrimOptions.Trim,
                    IgnoreBlankLines = true
                });

                var records = csv.GetRecords<AttendanceCsvRow>().ToList();
                var attendances = new List<Attendance>();


                var months = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"يناير", 1}, {"فبراير", 2}, {"مارس", 3}, {"ابريل", 4}, {"أبريل", 4},
            {"مايو", 5}, {"يونيو", 6}, {"يوليو", 7}, {"اغسطس", 8}, {"أغسطس", 8},
            {"سبتمبر", 9}, {"اكتوبر", 10}, {"أكتوبر", 10}, {"نوفمبر", 11}, {"ديسمبر", 12}
        };
                var monthPattern = string.Join("|", months.Keys.Select(m => Regex.Escape(m.ToLowerInvariant())));
                var regex = new Regex($@"({monthPattern})\s*(20\d{{2}})", RegexOptions.IgnoreCase);

                var staffRepo = _unitOfWork.Repository<Staff>();

                bool dateExtracted = false;

                foreach (var row in records)
                {
                    try
                    {
                        var fullName = row.FullName?.Trim().ToLower();
                        if (string.IsNullOrWhiteSpace(fullName))
                            continue;

                        var staff = await staffRepo
                            .Query(s => s.FullName.ToLower().Trim() == fullName)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (staff == null)
                        {
                            _logger.LogWarning("تجاهل سجل غير موجود الموظف: {FullName}", row.FullName);
                            continue;
                        }

                        if (!dateExtracted)
                        {

                            var cellsToCheck = new[] { row.FullName, row.Code };
                            foreach (var cellText in cellsToCheck)
                            {
                                if (!string.IsNullOrWhiteSpace(cellText))
                                {
                                    var cleanText = cellText.Trim().ToLower();
                                    var match = regex.Match(cleanText);
                                    if (match.Success)
                                    {
                                        extractedMonth = months.First(m => m.Key.Equals(match.Groups[1].Value, StringComparison.OrdinalIgnoreCase)).Value;
                                        extractedYear = int.Parse(match.Groups[2].Value);
                                        dateExtracted = true;
                                        break;
                                    }
                                }
                            }
                        }

                        if (string.IsNullOrWhiteSpace(staff.Code) || staff.Code.Trim() != row.Code)
                        {
                            staff.Code = row.Code;
                            staffRepo.Update(staff);
                        }

                        int? ToNullableInt(int? val) => val.HasValue ? val.Value : (int?)null;
                        double? ToNullableDouble(double? val) => val.HasValue ? val.Value : (double?)null;

                        var attendance = new Attendance
                        {
                            StaffId = staff.Id,
                            Month = extractedMonth,
                            Year = extractedYear,
                            VisaCode = row.VisaCode,
                            FullName = row.FullName,
                            ShiftHours = ToNullableDouble(row.ShiftHours),
                            DaysNumbers = ToNullableDouble(row.RequiredDays),
                            RequiredHours = ToNullableDouble(row.FingerprintDays),
                            FinerprintHours = ToNullableDouble(row.ActualDays),
                            ActualDays = ToNullableDouble(row.OfficialHolidays),
                            OfficalHolidays = ToNullableDouble(row.Fridays),
                            Fridays = ToNullableDouble(row.TotalDays),
                            TotalDays = ToNullableDouble(row.OvertimeOrDeduction),
                            AdditionalOrDiscount = ToNullableDouble(row.NetDays),
                            Status = AttendanceStatus.PendingEdit,
                            NetDays = ToNullableDouble(row.Notes),
                        };

                        attendances.Add(attendance);
                    }
                    catch (Exception innerEx)
                    {
                        _logger.LogWarning(innerEx, "خطأ أثناء معالجة سجل CSV للموظف: {FullName}", row.FullName);
                        continue;
                    }
                }

                if (!attendances.Any())
                    return ApiResponse<string>.Failure(new ErrorModel("لم يتم العثور على سجلات صالحة في الملف.", AppStatusCode.Failed));

                await _unitOfWork.Repository<Attendance>().AddRangeAsync(attendances, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("تم استيراد ملف الحضور بنجاح ({Count} سجل).", attendances.Count);
                return ApiResponse<string>.Success(AppErrors.AddSuccess, $"تم استيراد {attendances.Count} سجل بنجاح.");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "حدث خطأ أثناء استيراد ملف الحضور.");
                return ApiResponse<string>.Failure(new ErrorModel("حدث خطأ أثناء استيراد الملف، يرجى المحاولة لاحقًا.", AppStatusCode.Failed));
            }
        }


        #endregion



        //public async Task<ApiResponse<string>> ImportExcelAsync(IFormFile file, CancellationToken cancellationToken = default)
        //{
        //    if (file == null || file.Length == 0)
        //        return ApiResponse<string>.Failure(new ErrorModel("الملف فارغ.", AppStatusCode.Failed));

        //    var attendances = new List<Attendance>();

        //    try
        //    {
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //        using var stream = new MemoryStream();
        //        await file.CopyToAsync(stream, cancellationToken);
        //        using var package = new ExcelPackage(stream);
        //        var worksheet = package.Workbook.Worksheets.FirstOrDefault();

        //        if (worksheet == null)
        //            return ApiResponse<string>.Failure(new ErrorModel("لم يتم العثور على أي ورقة في الملف.", AppStatusCode.Failed));

        //        int rowCount = worksheet.Dimension.Rows;

        //        int? ToNullableInt(string text) =>
        //            int.TryParse(text, out var val) ? val : (int?)null;

        //        double? ToNullableDouble(string text) =>
        //            double.TryParse(text, out var val) ? val : (double?)null;



        //        int extractedMonth = DateTime.Now.Month;
        //        int extractedYear = DateTime.Now.Year;

        //        var months = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        //{
        //    {"يناير", 1}, {"فبراير", 2}, {"مارس", 3}, {"ابريل", 4}, {"أبريل", 4},
        //    {"مايو", 5}, {"يونيو", 6}, {"يوليو", 7}, {"اغسطس", 8}, {"أغسطس", 8},
        //    {"سبتمبر", 9}, {"اكتوبر", 10}, {"أكتوبر", 10}, {"نوفمبر", 11}, {"ديسمبر", 12}
        //};

        //        var monthPattern = string.Join("|", months.Keys.Select(m => Regex.Escape(m.ToLowerInvariant())));
        //        var regex = new Regex($@"({monthPattern})\s*(20\d{{2}})", RegexOptions.IgnoreCase);

        //        bool found = false;

        //        for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
        //        {
        //            var rawText = worksheet.Cells[1, col].Text;
        //            _logger.LogInformation($"Cell [1,{col}] raw text: '{rawText}'");


        //            var headerText = rawText?.Trim() ?? "";
        //            headerText = headerText.Replace("\u00A0", " ");
        //            headerText = Regex.Replace(headerText, @"\s+", " ");
        //            headerText = headerText.Normalize(NormalizationForm.FormC);
        //            headerText = headerText.ToLowerInvariant();

        //            _logger.LogInformation($"Cell [1,{col}] cleaned text: '{headerText}'");

        //            if (!string.IsNullOrWhiteSpace(headerText))
        //            {
        //                var match = regex.Match(headerText);
        //                if (match.Success)
        //                {
        //                    var monthName = match.Groups[1].Value;
        //                    extractedYear = int.Parse(match.Groups[2].Value);
        //                    extractedMonth = months.First(m => m.Key.Equals(monthName, StringComparison.OrdinalIgnoreCase)).Value;

        //                    _logger.LogInformation($"Extracted month: {extractedMonth}, year: {extractedYear} from text: '{headerText}'");
        //                    found = true;
        //                    break;
        //                }
        //            }
        //        }

        //        if (!found)
        //        {
        //            _logger.LogWarning("لم يتم العثور على أي خلية صالحة للشهر والسنة. سيتم استخدام التاريخ الحالي.");
        //        }

        //        _logger.LogInformation($"Final month used: {extractedMonth}, final year used: {extractedYear}");





        //        for (int row = 2; row <= rowCount; row++)
        //        {
        //            try
        //            {
        //                var code = worksheet.Cells[row, 1].Text.Trim();
        //                var fullName = worksheet.Cells[row, 3].Text.Trim().ToLower();

        //                var staffRepo = _unitOfWork.Repository<Staff>();


        //                var staff = await staffRepo
        //                    .Query(s => s.FullName.ToLower().Trim() == fullName)
        //                    .FirstOrDefaultAsync(cancellationToken);

        //                if (staff == null)
        //                {
        //                    _logger.LogWarning($"الصف رقم {row} تم تجاهله، الاسم غير موجود في قاعدة البيانات: {fullName}");
        //                    continue;
        //                }


        //                if (string.IsNullOrWhiteSpace(staff.Code) || staff.Code.Trim() != code)
        //                {
        //                    staff.Code = code;
        //                    staffRepo.Update(staff);
        //                }

        //                var branchId = ToNullableInt(worksheet.Cells[row, 2].Text.Trim());



        //                var attendance = new Attendance
        //                {
        //                    StaffId = staff.Id,
        //                    BranchId = branchId,
        //                    Month = extractedMonth,
        //                    Year = extractedYear,
        //                    VisaCode = worksheet.Cells[row, 2].Text.Trim(),
        //                    FullName = worksheet.Cells[row, 3].Text.Trim(),
        //                    ShiftHours = ToNullableDouble(worksheet.Cells[row, 4].Text.Trim()),
        //                    DaysNumbers = ToNullableDouble(worksheet.Cells[row, 5].Text.Trim()),
        //                    RequiredHours = ToNullableDouble(worksheet.Cells[row, 6].Text.Trim()),
        //                    FinerprintHours = ToNullableDouble(worksheet.Cells[row, 7].Text.Trim()),
        //                    ActualDays = ToNullableDouble(worksheet.Cells[row, 8].Text.Trim()),
        //                    OfficalHolidays = ToNullableDouble(worksheet.Cells[row, 9].Text.Trim()),
        //                    Fridays = ToNullableDouble(worksheet.Cells[row, 10].Text.Trim()),
        //                    TotalDays = ToNullableDouble(worksheet.Cells[row, 11].Text.Trim()),
        //                    AdditionalOrDiscount = ToNullableDouble(worksheet.Cells[row, 12].Text.Trim()),
        //                    NetDays = ToNullableDouble(worksheet.Cells[row, 13].Text.Trim()),
        //                    Status = AttendanceStatus.PendingEdit
        //                };

        //                attendances.Add(attendance);
        //            }
        //            catch (Exception innerEx)
        //            {
        //                _logger.LogWarning(innerEx, $"خطأ في قراءة الصف رقم {row}");
        //                continue;
        //            }
        //        }


        //        await _unitOfWork.CompleteAsync(cancellationToken);


        //        await _unitOfWork.Repository<Attendance>().AddRangeAsync(attendances, cancellationToken);
        //        await _unitOfWork.CompleteAsync(cancellationToken);

        //        return ApiResponse<string>.Success(AppErrors.Success, $"تم استيراد {attendances.Count} سجل من ملف Excel بنجاح.");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "حدث خطأ أثناء استيراد ملف Excel.");
        //        return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        //    }
        //}

        public async Task<ApiResponse<List<AttendanceImportPreviewDto>>> PreviewExcelAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                return ApiResponse<List<AttendanceImportPreviewDto>>.Failure(new ErrorModel("الملف فارغ.", AppStatusCode.Failed));

            var previewList = new List<AttendanceImportPreviewDto>();
            var missingStaffNames = new List<string>(); // لتجميع أسماء الموظفين غير الموجودين

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var stream = new MemoryStream();
                await file.CopyToAsync(stream, cancellationToken);
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                    return ApiResponse<List<AttendanceImportPreviewDto>>.Failure(new ErrorModel("لم يتم العثور على أي ورقة في الملف.", AppStatusCode.Failed));

                int rowCount = worksheet.Dimension.Rows;
                int? ToNullableInt(string text) => int.TryParse(text, out var val) ? val : (int?)null;
                double? ToNullableDouble(string text) => double.TryParse(text, out var val) ? val : (double?)null;

                int extractedMonth = DateTime.Now.Month;
                int extractedYear = DateTime.Now.Year;

                var months = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"يناير", 1}, {"فبراير", 2}, {"مارس", 3}, {"ابريل", 4}, {"أبريل", 4},
            {"مايو", 5}, {"يونيو", 6}, {"يوليو", 7}, {"اغسطس", 8}, {"أغسطس", 8},
            {"سبتمبر", 9}, {"اكتوبر", 10}, {"أكتوبر", 10}, {"نوفمبر", 11}, {"ديسمبر", 12}
        };
                var monthPattern = string.Join("|", months.Keys.Select(m => Regex.Escape(m.ToLowerInvariant())));
                var regex = new Regex($@"({monthPattern})\s*(20\d{{2}})", RegexOptions.IgnoreCase);

                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    var headerText = worksheet.Cells[1, col].Text?.Trim().ToLower() ?? "";
                    var match = regex.Match(headerText);
                    if (match.Success)
                    {
                        var monthName = match.Groups[1].Value;
                        extractedYear = int.Parse(match.Groups[2].Value);
                        extractedMonth = months.First(m => m.Key.Equals(monthName, StringComparison.OrdinalIgnoreCase)).Value;
                        break;
                    }
                }

                var staffRepo = _unitOfWork.Repository<Staff>();

                for (int row = 3; row <= rowCount; row++)
                {
                    var code = worksheet.Cells[row, 1].Text.Trim();
                    var fullName = worksheet.Cells[row, 3].Text.Trim();

                    if (string.IsNullOrWhiteSpace(fullName) && string.IsNullOrWhiteSpace(code))
                        continue;


                    var staff = await staffRepo
                        .Query(s => s.FullName.ToLower().Trim() == fullName.ToLower())
                        .FirstOrDefaultAsync(cancellationToken);

                    if (staff == null)
                    {
                        missingStaffNames.Add(fullName);
                        continue;
                    }

                    staff.Code = code;
                    staffRepo.Update(staff);

                    var branchId = ToNullableInt(worksheet.Cells[row, 2].Text.Trim());

                    previewList.Add(new AttendanceImportPreviewDto
                    {
                        StaffId = staff.Id,
                        FullName = fullName,
                        StaffExists = true,
                        BranchId = branchId,
                        VisaCode = worksheet.Cells[row, 2].Text.Trim(),
                        ShiftHours = ToNullableDouble(worksheet.Cells[row, 4].Text.Trim()),
                        DaysNumber = ToNullableDouble(worksheet.Cells[row, 5].Text.Trim()),
                        RequiredHours = ToNullableDouble(worksheet.Cells[row, 6].Text.Trim()),
                        FingerprintHours = ToNullableDouble(worksheet.Cells[row, 7].Text.Trim()),
                        ActualDays = ToNullableDouble(worksheet.Cells[row, 8].Text.Trim()),
                        OfficalHolidays = ToNullableDouble(worksheet.Cells[row, 9].Text.Trim()),
                        Fridays = ToNullableDouble(worksheet.Cells[row, 10].Text.Trim()),
                        TotalDays = ToNullableDouble(worksheet.Cells[row, 11].Text.Trim()),
                        AdditionalOrDiscount = ToNullableDouble(worksheet.Cells[row, 12].Text.Trim()),
                        NetDays = ToNullableDouble(worksheet.Cells[row, 13].Text.Trim()),
                        Month = extractedMonth,
                        Year = extractedYear
                    });
                }
                await _unitOfWork.CompleteAsync(cancellationToken);

                if (missingStaffNames.Any())
                {
                    string names = string.Join(", ", missingStaffNames.Distinct());
                    return ApiResponse<List<AttendanceImportPreviewDto>>.Failure(new ErrorModel($"هذه الأسماء غير موجودة في جدول الموظفين: {names}", AppStatusCode.Failed));
                }

                return ApiResponse<List<AttendanceImportPreviewDto>>.Success(AppErrors.Success, previewList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استعراض ملف Excel.");
                return ApiResponse<List<AttendanceImportPreviewDto>>.Failure(AppErrors.TransactionFailed);
            }
        }



        public async Task<ApiResponse<string>> SaveAttendancesAsync([FromBody] List<AttendanceImportPreviewDto> attendances, CancellationToken cancellationToken = default)
        {
            if (attendances == null || attendances.Count == 0)
                return ApiResponse<string>.Failure(new ErrorModel("قائمة الحضور فارغة.", AppStatusCode.Failed));

            try
            {

                var attendanceRepo = _unitOfWork.Repository<Attendance>();

                var entities = attendances.Select(a => new Attendance
                {
                    StaffId = a.StaffId ?? 0,
                    BranchId = a.BranchId,
                    Month = a.Month,
                    Year = a.Year,
                    VisaCode = a.VisaCode,
                    FullName = a.FullName,
                    ShiftHours = a.ShiftHours,
                    DaysNumbers = a.DaysNumber,
                    RequiredHours = a.RequiredHours,
                    FinerprintHours = a.FingerprintHours,
                    ActualDays = a.ActualDays,
                    OfficalHolidays = a.OfficalHolidays,
                    Fridays = a.Fridays,
                    TotalDays = a.TotalDays,
                    AdditionalOrDiscount = a.AdditionalOrDiscount,
                    NetDays = a.NetDays,
                    Status = AttendanceStatus.PendingEdit
                }).ToList();

                await attendanceRepo.AddRangeAsync(entities, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success, $"تم حفظ {entities.Count} سجل بنجاح.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حفظ بيانات الحضور.");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }








        #region Approve Attendance
        public async Task<ApiResponse<string>> ApproveAttendanceAsync(List<int> attendanceIds, CancellationToken cancellationToken = default)
        {
            if (attendanceIds == null || !attendanceIds.Any())
                return ApiResponse<string>.Failure(new ErrorModel("يجب اختيار سجلات الحضور أولًا.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var attendanceRepo = _unitOfWork.Repository<Attendance>();


                var attendances = await attendanceRepo.Query(
                    x => attendanceIds.Contains(x.Id) && x.Status == AttendanceStatus.PendingApproval,
                    asNoTracking: false
                ).ToListAsync(cancellationToken);

                if (!attendances.Any())
                    return ApiResponse<string>.Failure(new ErrorModel("لم يتم العثور على أي سجلات بانتظار الاعتماد.", AppStatusCode.NotFound));

                foreach (var att in attendances)
                {
                    att.Status = AttendanceStatus.Approved;
                    att.UpdatedOn = DateTime.UtcNow;
                    attendanceRepo.Update(att);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("تم اعتماد {Count} من سجلات الحضور.", attendances.Count);
                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, $"تم اعتماد {attendances.Count} من سجلات الحضور بنجاح.");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "حدث خطأ أثناء اعتماد سجلات الحضور.");
                return ApiResponse<string>.Failure(new ErrorModel("حدث خطأ أثناء عملية الاعتماد، يرجى المحاولة لاحقًا.", AppStatusCode.Failed));
            }
        }

        #endregion

        #region Edit Attendance
        public async Task<ApiResponse<string>> EditAttendanceAsync(int id, EditAttendanceRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null)
                return ApiResponse<string>.Failure(new ErrorModel("بيانات الطلب غير صالحة.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var attendanceRepo = _unitOfWork.Repository<Attendance>();
                var attendance = await attendanceRepo.GetByIdAsync(id, cancellationToken);

                if (attendance == null)
                    return ApiResponse<string>.Failure(new ErrorModel("سجل الحضور غير موجود.", AppStatusCode.NotFound));

                if (attendance.Status == AttendanceStatus.Approved)
                    return ApiResponse<string>.Failure(new ErrorModel("لا يمكن تعديل سجل حضور معتمد.", AppStatusCode.Failed));


                attendance.TotalDays = request.TotalDays;
                attendance.AdditionalOrDiscount = request.NetDays;
                attendance.NetDays = request.NetDays;
                attendance.Status = AttendanceStatus.PendingApproval;
                attendance.UpdatedOn = DateTime.UtcNow;

                attendanceRepo.Update(attendance);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("تم تعديل سجل الحضور (ID: {Id}) بنجاح.", id);
                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, "تم تعديل سجل الحضور بنجاح وبانتظار الاعتماد.");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "حدث خطأ أثناء تعديل سجل الحضور (ID: {Id}).", id);
                return ApiResponse<string>.Failure(new ErrorModel("حدث خطأ أثناء تعديل سجل الحضور، يرجى المحاولة لاحقًا.", AppStatusCode.Failed));
            }
        }

        #endregion

        #region Get All Attendance
        public async Task<ApiResponse<PagedResponse<AttendanceListResponse>>> GetAllAsync(
            SearchRequest searchRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var attendanceRepo = _unitOfWork.Repository<Attendance>();

                var spec = new AttendanceSpecification(searchRequest);
                var attendances = await attendanceRepo.ListAsync(spec, cancellationToken);

                var countSpec = new AttendanceSpecification(searchRequest);
                countSpec.DisablePagination();
                var totalCount = await attendanceRepo.CountBySpecAsync(countSpec, cancellationToken);

                var attendanceList = attendances.Select(a => new AttendanceListResponse
                {
                    Id = a.Id,
                    StaffId = a.StaffId,
                    StaffName = a.Staff?.FullName ?? string.Empty,
                    Month = a.Month,
                    Year = a.Year,
                    VisaCode = a.VisaCode,
                    ShiftHours = a.ShiftHours,
                    DaysNumber = a.DaysNumbers,
                    RequiredHours = a.RequiredHours,
                    FingerprintHours = a.FinerprintHours,
                    ActualDays = a.ActualDays,
                    OfficalHolidays = a.OfficalHolidays,
                    Fridays = a.Fridays,
                    TotalDays = a.TotalDays,
                    AdditionalOrDiscount = a.AdditionalOrDiscount,
                    NetDays = a.NetDays,
                    Status = a.Status.ToString(),
                    BranchName = a.Branch?.Name ?? string.Empty,
                    IsDeleted = a.IsDeleted,
                }).ToList();

                var pagedResponse = new PagedResponse<AttendanceListResponse>(
                    attendanceList,
                    totalCount,
                    searchRequest.PageNumber,
                    searchRequest.PageSize
                );

                return ApiResponse<PagedResponse<AttendanceListResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع سجلات الحضور");
                return ApiResponse<PagedResponse<AttendanceListResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        #endregion

        #region Attendance Salaries
        public async Task<ApiResponse<DataTable>> GetAllAttendanceSalariesAsync(PagingFilterModel filter, CancellationToken cancellationToken = default)
        {
            try
            {
                var searchText = filter.FilterList?.FirstOrDefault(i => i.CategoryName == "SearchText")?.ItemValue;
                var fromDate = filter.FilterList?.FirstOrDefault(i => i.CategoryName == "Date")?.FromDate;
                var toDate = filter.FilterList?.FirstOrDefault(i => i.CategoryName == "Date")?.ToDate;

                var parameters = new[]
                {
                new SqlParameter("@SearchText", searchText ?? (object)DBNull.Value),
                new SqlParameter("@CurrentPage", filter.CurrentPage),
                new SqlParameter("@PageSize", filter.PageSize),
                new SqlParameter("@FromDate", fromDate ?? (object)DBNull.Value),
                new SqlParameter("@ToDate", toDate ?? (object)DBNull.Value)
            };

                var dataTable = await _sQLHelper.ExecuteDataTableAsync("[finance].[SP_GetAllAttendanceSalaries]", parameters);

                int totalCount = dataTable.Rows.Count > 0 && dataTable.Columns.Contains("TotalCount")
                    ? dataTable.Rows[0].Field<int?>("TotalCount") ?? 0
                    : dataTable.Rows.Count;

                _logger.LogInformation("تم جلب {Count} من سجلات Attendance Salaries بنجاح.", totalCount);
                return ApiResponse<DataTable>.Success(AppErrors.Success, dataTable);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب بيانات Attendance Salaries.");
                return ApiResponse<DataTable>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> AddAttendaceSalariesAsync(List<AttendanceSalary> model, CancellationToken cancellationToken = default)
        {
            if (model == null || !model.Any())
                return ApiResponse<string>.Failure(new ErrorModel("لم يتم إرسال أي بيانات لإضافتها.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                await _unitOfWork.Repository<AttendanceSalary>().AddRangeAsync(model, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("تمت إضافة {Count} من سجلات Attendance Salaries بنجاح.", model.Count);
                return ApiResponse<string>.Success(AppErrors.AddSuccess, $"تمت إضافة {model.Count} من سجلات المرتبات بنجاح.");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "حدث خطأ أثناء إضافة Attendance Salaries.");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
        #endregion

        #region Delete Attendance
        public async Task<ApiResponse<string>> DeleteAttendanceAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ApiResponse<string>.Failure(new ErrorModel("رقم السجل غير صالح.", AppStatusCode.Failed));

            try
            {
                var attendanceRepo = _unitOfWork.Repository<Attendance>();
                var attendance = await attendanceRepo.GetByIdAsync(id, cancellationToken);

                if (attendance == null)
                    return ApiResponse<string>.Failure(new ErrorModel("سجل الحضور غير موجود.", AppStatusCode.NotFound));

                if (attendance.Status == AttendanceStatus.Approved)
                    return ApiResponse<string>.Failure(new ErrorModel("لا يمكن حذف سجل حضور معتمد.", AppStatusCode.Failed));


                attendance.IsDeleted = !attendance.IsDeleted;
                attendanceRepo.Update(attendance);
                await _unitOfWork.CompleteAsync(cancellationToken);

                _logger.LogInformation("تم حذف سجل الحضور (ID: {Id}) بنجاح.", id);
                return ApiResponse<string>.Success(AppErrors.DeleteSuccess, "تمت العملية بنجاح.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف سجل الحضور (ID: {Id}).", id);
                return ApiResponse<string>.Failure(new ErrorModel("حدث خطأ أثناء تغير حالة سجل الحضور، يرجى المحاولة لاحقًا.", AppStatusCode.Failed));
            }
        }

        #endregion



        private class AttendanceCsvRow
        {

            public string? Code { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string? VisaCode { get; set; }
            public double? ShiftHours { get; set; }
            public double? RequiredDays { get; set; }
            public double? FingerprintDays { get; set; }
            public double? ActualDays { get; set; }
            public double? OfficialHolidays { get; set; }
            public double? Fridays { get; set; }
            public double? TotalDays { get; set; }
            public double? OvertimeOrDeduction { get; set; }
            public double? NetDays { get; set; }
            public double? Notes { get; set; }
            public int? Month { get; set; }
            public int? Year { get; set; }
        }


    }
}
