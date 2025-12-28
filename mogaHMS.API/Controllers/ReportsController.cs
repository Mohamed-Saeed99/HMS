using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.Reports;
using mogaHMS.Domain.Wrappers;
using mogaHMS.Services.Services.ReportsModule;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : SecureApiController
    {
        private readonly IReportService _reportService;
        private readonly IStoreReportService _storeReportService;
        private readonly IAccountReportService _accountReportService;
        private readonly IProfitsLossesReportService _profitsLossesReportService;
        private readonly IEmpSalariesReportService _empSalariesReportService;
        private readonly IEmpInsuranceTaxReportService _empInsuranceTaxReportService;
        private readonly IEmployeeRatingReportService _employeeRatingReportService;
        private readonly IKpiService _kpiService;
        private readonly ISupplierReportService _supplierReportService;
        private readonly ICashFlowReportService _cashFlowReportService;
        private readonly IEmpTurnoverReportService _empTurnoverReportService;
        private readonly IVacationReportService _vacationReportService;
        private readonly IPunishmentReportService _punishmentReportService;
        private readonly IAttendanceReportService _attendanceReportService;


        public ReportsController(IReportService reportService ,
                                 IStoreReportService storeReportService,
                                 IAccountReportService accountReportService,
                                 IKpiService kpiService,
                                 IProfitsLossesReportService profitsLossesReportService,
                                 IEmpSalariesReportService empSalariesReportService,
                                 IEmpInsuranceTaxReportService empInsuranceTaxReportService,
                                 IEmployeeRatingReportService employeeRatingReportService,
                                 ISupplierReportService supplierReportService,
                                 ICashFlowReportService cashFlowReportService,
                                 IEmpTurnoverReportService empTurnoverReportService,
                                 IVacationReportService vacationReportService,
                                 IPunishmentReportService punishmentReportService,
                                 IAttendanceReportService attendanceReportService)
        {
            _reportService = reportService;
            _storeReportService = storeReportService;
            _accountReportService = accountReportService;
            _profitsLossesReportService = profitsLossesReportService;
            _empSalariesReportService = empSalariesReportService;
            _empInsuranceTaxReportService = empInsuranceTaxReportService;
            _employeeRatingReportService = employeeRatingReportService;
            _kpiService = kpiService;
            _supplierReportService = supplierReportService;
            _cashFlowReportService = cashFlowReportService;
            _empTurnoverReportService = empTurnoverReportService;
            _vacationReportService = vacationReportService;
            _punishmentReportService = punishmentReportService;
            _attendanceReportService = attendanceReportService;
        }

        [HttpGet("medical-services")]
        public async Task<ActionResult<ApiResponse<List<MedicalServiceReportResult>>>>GetMedicalServicesReport([FromQuery] GetMedicalServicesReportRequest request,CancellationToken cancellationToken)
        {
            var result = await _reportService.GetMedicalServicesReportAsync(request, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("services-by-department")]
        public async Task<ActionResult<ApiResponse<List<ServicesByDepartmentReportResult>>>> GetServicesByDepartmentReport( [FromQuery] GetServicesByDepartmentReportRequest request, CancellationToken cancellationToken)
        {
            var result = await _reportService.GetServicesByDepartmentReportAsync(request, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("patients/new-returning")]
        public async Task<ActionResult<ApiResponse<PatientsStatisticsReportResult>>> GetPatientsNewAndReturningReport([FromQuery] GetPatientsReportRequest request, CancellationToken cancellationToken)
        {
            var result = await _reportService.GetPatientsNewAndReturningReportAsync(request, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("trends")]
        public async Task<ActionResult<ApiResponse<TrendsReportResponse>>> GetTrendsReport( [FromQuery] GetTrendsReportRequest request, CancellationToken cancellationToken)
        {
            if (request.FromDate == default || request.ToDate == default)
            {
                return BadRequest(ApiResponse<TrendsReportResponse>.Failure(
                    AppErrors.InvalidInput));
            }

            var result = await _reportService.GetTrendsReportAsync(request, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("performance")]
        public async Task<ActionResult<ApiResponse<PerformanceReportResponse>>> GetPerformanceReport([FromQuery] GetPerformanceReportRequest request, CancellationToken cancellationToken)
        {
            if (request.FromDate == default || request.ToDate == default)
            {
                return BadRequest(ApiResponse<PerformanceReportResponse>.Failure(AppErrors.InvalidInput));
            }

            var result = await _reportService.GetPerformanceReportAsync(request, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("executive")]
        public async Task<ActionResult<ApiResponse<ExecutiveReportResponse>>> GetExecutiveReport( [FromQuery] GetExecutiveReportRequest request,CancellationToken cancellationToken)
        {
            if (request.FromDate == default || request.ToDate == default)
                return BadRequest(ApiResponse<ExecutiveReportResponse>.Failure(AppErrors.InvalidInput));

            var result = await _reportService.GetExecutiveReportAsync(request, cancellationToken);

            return Ok(result);
        }

        [HttpGet("intelligence")]
        public async Task<ActionResult<ApiResponse<HospitalInsightResponse>>> GetHospitalIntelligence(CancellationToken cancellationToken)
        {
            var result = await _reportService.GetHospitalInsightsAsync(cancellationToken);

            return Ok(result);
        }


        [HttpGet("accounts/{accountId}/ledger")]
        public async Task<IActionResult> GetAccountReport(int accountId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        {
            var result = await _accountReportService.GetAccountReportAsync(accountId, fromDate, toDate, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("accounts/trial-balance")]
        public async Task<IActionResult> GetTrialBalance([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        {
            var result = await _accountReportService.GetTrialBalanceAsync(fromDate, toDate, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("accounts/balance-sheet")]
        public async Task<IActionResult> GetBalanceSheet([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        {
            var result = await _accountReportService.GetBalanceSheetAsync(fromDate, toDate, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("accounts/income-statement")]
        public async Task<IActionResult> GetIncomeStatement([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        {
            var result = await _accountReportService.GetIncomeStatementAsync(fromDate, toDate, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("accounts/financial-analysis")]
        public async Task<IActionResult> GetFinancialAnalysis([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        {
            var result = await _accountReportService.GetFinancialAnalysisAsync(fromDate, toDate, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("accounts/cash-flow")]
        public async Task<IActionResult> GetCashFlow([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        {
            var result = await _accountReportService.GetCashFlowReportAsync(fromDate, toDate, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        //[HttpGet("overdue-customers")]
        //public async Task<IActionResult> GetOverdueCustomers([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        //{
        //    var result = await _cashFlowReportService.GetOverdueCustomersAsync(fromDate, toDate, cancellationToken);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}

        //[HttpGet("debt-aging")]
        //public async Task<ApiResponse<GetDebtAgingResponse>> GetDebtAgingReport(
        //[FromQuery] DateTime fromDate,
        //[FromQuery] DateTime toDate,
        //[FromQuery] int? customerId = null,
        //CancellationToken cancellationToken = default)
        //{
        //    return await _cashFlowReportService.GetDebtAgingReportAsync(fromDate, toDate, customerId, cancellationToken);
        //}

        //[HttpGet("accounts/company-performance")]
        //public async Task<IActionResult> GetCompanyPerformance([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        //{
        //    var result = await _accountReportService.GetCompanyPerformanceAsync(fromDate, toDate, cancellationToken);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}



        [HttpGet("stores/{storeId}/movements")]
        public async Task<IActionResult> GetStoreMovements(int storeId, [FromQuery] GetStoresMovementsRequest request, CancellationToken cancellationToken)
        {
            var result = await _storeReportService.GetStoreMovementsAsync(storeId, request, cancellationToken);
            return Ok(result);
        }

        [HttpGet("stores/{storeId}/items/order-limit")]
        public async Task<IActionResult> GetItemsOrderLimit(int storeId, CancellationToken cancellationToken)
        {
            var result = await _storeReportService.GetItemsOrderLimitAsync(storeId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("stores/{storeId}/rate")]
        public async Task<IActionResult> GetStoreRate(int storeId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
        {
            var result = await _storeReportService.GetStoreRateAsync(storeId, fromDate, toDate, cancellationToken);
            return Ok(result);
        }

        //[HttpGet("reports/profits")]
        //public async Task<IActionResult> GetProfits([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
        //{
        //    var data = await _profitsLossesReportService.GetProfitsAsync(year, month, cancellationToken);
        //    return Ok(data);
        //}

        //[HttpGet("reports/losses")]
        //public async Task<IActionResult> GetLosses([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
        //{
        //    var data = await _profitsLossesReportService.GetLossesAsync(year, month, cancellationToken);
        //    return Ok(data);
        //}
        [HttpGet("profit-losses")]
        public async Task<IActionResult> GetProfitLossReport([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
        {
            var data = await _profitsLossesReportService.GetProfitLossReportAsync(year, month, cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب تقرير الأرباح والخسائر بنجاح",
                result = data
            });
        }

        [HttpGet("cash-flow")]
        public async Task<IActionResult> GetCashFlowReportAsync([FromQuery] int year, CancellationToken cancellationToken)
        {
            var data = await _cashFlowReportService.GetCashFlowReportAsync(year, cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب تقرير التدفقات النقدية بنجاح",
                result = data
            });
        }

        [HttpGet("reports/employee-salaries")]
        public async Task<IActionResult> GetEmployeeSalariesReport(
            [FromQuery] int month,
            [FromQuery] int year,
            CancellationToken cancellationToken)
        {
            var result = await _empSalariesReportService.GetAllEmpSalariesAsync(month, year, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("reports/employee-insurance-tax")]
        public async Task<IActionResult> GetEmployeeInsuranceTaxReport(CancellationToken cancellationToken)
        {
            var result = await _empInsuranceTaxReportService.GetAllEmpInsuranceTaxAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }



        //[HttpPost("kpi")]
        //public async Task<IActionResult> GetKpiReport([FromBody] GetKpiRequest request, CancellationToken cancellationToken)
        //{
        //    var result = await _kpiService.GetKpiReportAsync(request, cancellationToken);
        //    return Ok(result);
        //}

        [HttpPost("active-suppliers")]
        public async Task<IActionResult> GetActiveSuppliersReport([FromBody] ActiveSuppliersRequest request, CancellationToken cancellationToken)
        {
            var result = await _supplierReportService.GetActiveSuppliersReportAsync(
                request.FromDate,
                request.ToDate,
                cancellationToken
            );

            return Ok(result);
        }

        [HttpPost("supplier-performance")]
        public async Task<IActionResult> GetSupplierPerformanceReportAsync([FromBody] GetSupplierPerformanceRequest request, CancellationToken cancellationToken)
        {
            var result = await _supplierReportService.GetSupplierPerformanceReportAsync(
                request.FromDate,
                request.ToDate,
                cancellationToken
            );

            return Ok(result);
        }

        [HttpGet("reports/employee-ratings")]
        public async Task<IActionResult> GetEmployeeRatings(CancellationToken cancellationToken)
        {
            var result = await _employeeRatingReportService.GetEmployeeRatingsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("reports/employee-turnover")]
        public async Task<IActionResult> GetEmployeeTurnoverReport(CancellationToken cancellationToken)
        {
            var result = await _empTurnoverReportService.GetEmployeeTurnoverAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("reports/employee-vacations")]
        public async Task<IActionResult> GetEmployeeVacations([FromQuery] string employeeName, CancellationToken cancellationToken)
        {
            var result = await _vacationReportService.GetEmployeeVacationsByNameAsync(employeeName, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("reports/employee-punishments")]
        public async Task<IActionResult> GetEmployeePunishments([FromQuery] string employeeName, CancellationToken cancellationToken)
        {
            var result = await _punishmentReportService.GetEmployeePunishmentsByNameAsync(employeeName, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("by-month-year")]
        public async Task<IActionResult> GetAttendanceByMonthYear(
        [FromQuery] int month,
        [FromQuery] int year,
        CancellationToken cancellationToken)
        {
            var result = await _attendanceReportService.GetAttendanceByMonthYearAsync(month, year, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

    }
}
