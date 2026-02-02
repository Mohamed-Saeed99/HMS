using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Reports
{
    public interface IAccountReportService
    {
        Task<ApiResponse<IReadOnlyList<AccountReportResponse>>> GetAccountReportAsync(int accountId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default); // تقرير حساب الأستاذ
        Task<ApiResponse<IReadOnlyList<TrialBalanceResponse>>> GetTrialBalanceAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default); // ميزان المراجعة
        Task<ApiResponse<BalanceSheetResponse>> GetBalanceSheetAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default); // الميزانية العمومية
        Task<ApiResponse<IncomeStatementReportResponse>> GetIncomeStatementAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default); // قائمة الدخل
        Task<ApiResponse<FinancialAnalysisResponse>> GetFinancialAnalysisAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default); // التحليل المالي
        Task<ApiResponse<CashFlowReportResponse>> GetCashFlowReportAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default); // تقرير التدفقات النقدية
        //Task<ApiResponse<CompanyPerformanceResponse>> GetCompanyPerformanceAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default); // تقرير الاداء العام للشركه


        // NEW VERSIONS
        Task<ApiResponse<IReadOnlyList<TrialBalanceResponseV2>>> GetTrialBalanceAsyncV2(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default); // ميزان المراجعة
    }

}
