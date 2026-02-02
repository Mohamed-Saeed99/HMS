using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule
{
    public class CashFlowReportService : ICashFlowReportService
    {
        private readonly IAccountReportService _accountReportService;
        private readonly IDailyRestrictionService _dailyRestrictionService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProfitsLossesReportService _profitsService;
        private readonly ILogger<CashFlowReportService> _logger;

        public CashFlowReportService(
            IAccountReportService accountReportService,
            IDailyRestrictionService dailyRestrictionService,
            IProfitsLossesReportService profitsService,
            IUnitOfWork unitOfWork,
            ILogger<CashFlowReportService> logger)
        {
            _accountReportService = accountReportService;
            _dailyRestrictionService = dailyRestrictionService;
            _profitsService = profitsService;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<ApiResponse<CashFlowReportDto>> GetCashFlowReportAsync(int year, CancellationToken cancellationToken = default)
        {
            try
            {
                var fromDate = new DateTime(year, 1, 1);
                var toDate = new DateTime(year, 12, 31);

                var accountRepo = _unitOfWork.Repository<AccountTree>();

                var cashAccounts = await accountRepo
                    .Query(x => !x.IsDeleted && (x.NameAR.Contains("الخزينة") || x.NameAR.Contains("البنك") || x.NameAR.Contains("النقدية")))
                    .ToListAsync(cancellationToken);

                var clientAccounts = await accountRepo
                    .Query(x => !x.IsDeleted && (x.NameAR.Contains("العملاء") || x.NameAR.Contains("المدينون")))
                    .ToListAsync(cancellationToken);

                var supplierAccounts = await accountRepo
                    .Query(x => !x.IsDeleted && (x.NameAR.Contains("الموردين") || x.NameAR.Contains("الدائنون")))
                    .ToListAsync(cancellationToken);

                var inventoryAccounts = await accountRepo
                    .Query(x => !x.IsDeleted && x.NameAR.Contains("المخزون"))
                    .ToListAsync(cancellationToken);

                var fixedAssetAccounts = await accountRepo
                    .Query(x => !x.IsDeleted && (x.ParentAccountId == 5 || x.Id == 5 || x.NameAR.Contains("أصول ثابتة")))
                    .ToListAsync(cancellationToken);

                var loanAccounts = await accountRepo
                    .Query(x => !x.IsDeleted && (x.NameAR.Contains("قرض") || x.NameAR.Contains("قروض") || x.Id == 40 || x.Id == 48))
                    .ToListAsync(cancellationToken);

                var capitalAccounts = await accountRepo
                    .Query(x => !x.IsDeleted && (x.NameAR.Contains("رأس المال") || x.ParentAccountId == 49 || x.Id == 50))
                    .ToListAsync(cancellationToken);

                async Task<decimal> SumAccountAsync(int accountId)
                {
                    var r = await _accountReportService.GetAccountReportAsync(accountId, fromDate, toDate, cancellationToken);
                    if (!r.IsSuccess || r.Result == null || !r.Result.Any()) return 0m;
                    return r.Result.Sum(x => (x.Debits ?? 0m) - (x.Credits ?? 0m));
                }

                decimal clientsTotal = 0m;
                decimal suppliersTotal = 0m;
                decimal inventoryTotal = 0m;
                decimal fixedAssetsTotal = 0m;
                decimal financingTotal = 0m;

                foreach (var acc in clientAccounts)
                {
                    var s = await SumAccountAsync(acc.Id);
                    clientsTotal += s;
                    _logger.LogDebug("Client {Id} ({Name}) change = {Sum}", acc.Id, acc.NameAR, s);
                }

                foreach (var acc in supplierAccounts)
                {
                    var s = await SumAccountAsync(acc.Id);
                    suppliersTotal += s;
                    _logger.LogDebug("Supplier {Id} ({Name}) change = {Sum}", acc.Id, acc.NameAR, s);
                }

                foreach (var acc in inventoryAccounts)
                {
                    var s = await SumAccountAsync(acc.Id);
                    inventoryTotal += s;
                    _logger.LogDebug("Inventory {Id} ({Name}) change = {Sum}", acc.Id, acc.NameAR, s);
                }

                foreach (var acc in fixedAssetAccounts)
                {
                    var s = await SumAccountAsync(acc.Id);
                    fixedAssetsTotal += s;
                    _logger.LogDebug("FixedAsset {Id} ({Name}) change = {Sum}", acc.Id, acc.NameAR, s);
                }

                foreach (var acc in loanAccounts.Concat(capitalAccounts))
                {
                    var s = await SumAccountAsync(acc.Id);
                    financingTotal += s;
                    _logger.LogDebug("Financing {Id} ({Name}) change = {Sum}", acc.Id, acc.NameAR, s);
                }

                var profitLossReport = await _profitsService.GetProfitLossReportAsync(year, 10, cancellationToken);
                var netProfit = profitLossReport?.NetProfit ?? 0m;

                var operatingAdjustment = -clientsTotal + suppliersTotal - inventoryTotal;
                var operatingFromNetProfit = netProfit + operatingAdjustment;

                var investingCashFlow = -fixedAssetsTotal;
                var financingCashFlow = financingTotal;

                decimal cashBeginning = 0m;
                decimal cashEnding = 0m;
                foreach (var acc in cashAccounts)
                {
                    var rpt = await _accountReportService.GetAccountReportAsync(acc.Id, fromDate, toDate, cancellationToken);
                    if (rpt.IsSuccess && rpt.Result != null && rpt.Result.Any())
                    {
                        cashBeginning += rpt.Result.First().Balance ?? 0m;
                        cashEnding += rpt.Result.Last().Balance ?? 0m;
                    }
                }

                var result = new CashFlowReportDto
                {
                    Year = year,
                    NetProfit = Math.Round(netProfit, 2),
                    OperatingCashFlow = Math.Round(operatingFromNetProfit, 2),
                    InvestingCashFlow = Math.Round(investingCashFlow, 2),
                    FinancingCashFlow = Math.Round(financingCashFlow, 2),
                    BeginningCash = Math.Round(cashBeginning, 2),
                    EndingCash = Math.Round(cashEnding, 2),
                    Details = new List<CashFlowDetail>
            {
                new CashFlowDetail("صافي الربح", netProfit),
                new CashFlowDetail("التغير في حسابات العملاء", -clientsTotal),
                new CashFlowDetail("التغير في حسابات الموردين", suppliersTotal),
                new CashFlowDetail("التغير في المخزون", -inventoryTotal),
                new CashFlowDetail("صافي التدفقات من الأنشطة التشغيلية", operatingFromNetProfit),
                new CashFlowDetail("صافي التدفقات من الأنشطة الاستثمارية", investingCashFlow),
                new CashFlowDetail("صافي التدفقات من الأنشطة التمويلية", financingCashFlow),
                new CashFlowDetail("النقدية أول المدة", cashBeginning),
                new CashFlowDetail("النقدية آخر المدة", cashEnding)
            }
                };

                return ApiResponse<CashFlowReportDto>.Success(AppErrors.Success, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating cash flow report");
                return ApiResponse<CashFlowReportDto>.Failure(AppErrors.TransactionFailed);
            }
        }

        //public async Task<ApiResponse<GetOverdueCustomersResponse>> GetOverdueCustomersAsync(
        //    DateTime fromDate,
        //    DateTime toDate,
        //    CancellationToken cancellationToken = default)
        //{
        //    var invoices = await _unitOfWork.Repository<Invoice>()
        //        .Query(x =>
        //            x.Date >= fromDate &&
        //            x.Date <= toDate &&
        //            x.Status != InvoiceStatus.Paid &&
        //            x.IsDeleted == false)
        //        .Include(x => x.Customer)
        //        .Select(x => new
        //        {
        //            x.CustomerId,
        //            CustomerName = x.Customer.Name,
        //            x.InvoiceNumber,
        //            x.Date,
        //            x.RemainingAmount
        //        })
        //        .ToListAsync(cancellationToken);

        //    var grouped = invoices
        //        .GroupBy(x => new { x.CustomerId, x.CustomerName })
        //        .Select(g => new OverdueCustomerDto
        //        {
        //            CustomerId = g.Key.CustomerId,
        //            CustomerName = g.Key.CustomerName,
        //            TotalInvoices = g.Count(),
        //            TotalDueAmount = g.Sum(x => x.RemainingAmount),
        //            AverageDelayDays = (int)g.Average(x =>
        //                (DateTime.Now - x.Date.Value).TotalDays),

        //            Invoices = g.Select(i => new OverdueInvoiceDto
        //            {
        //                InvoiceNumber = i.InvoiceNumber,
        //                InvoiceDate = i.Date.Value,
        //                RemainingAmount = i.RemainingAmount,
        //                DaysDelayed = i.Date.HasValue ? (int)(DateTime.Now - i.Date.Value).TotalDays : 0,
        //            }).ToList()
        //        })
        //        .ToList();

        //    var result = new GetOverdueCustomersResponse
        //    {
        //        FromDate = fromDate,
        //        ToDate = toDate,
        //        TotalOverdueAmount = grouped.Sum(x => x.TotalDueAmount),
        //        TotalCustomers = grouped.Count,
        //        Data = grouped
        //    };

        //    return ApiResponse<GetOverdueCustomersResponse>.Success(AppErrors.Success, result);
        //}


        //public async Task<ApiResponse<GetDebtAgingResponse>> GetDebtAgingReportAsync(DateTime fromDate, DateTime toDate, int? customerId = null, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var invoicesQuery = _unitOfWork.Repository<Invoice>()
        //            .Query(x => x.Date >= fromDate &&
        //                        x.Date <= toDate &&
        //                        x.IsDeleted == false);

        //        // تصفية حسب حالة الفاتورة (مش مدفوع بالكامل)
        //        invoicesQuery = invoicesQuery.Where(x =>
        //            x.Payments.Sum(p => p.Amount) < x.TotalWithTax);


        //        var invoices = await invoicesQuery
        //            .Include(x => x.Payments)
        //            .Select(x => new
        //            {
        //                // جرب الأسماء المختلفة للعميل
        //                CustomerId = x.CustomerId,
        //                CustomerName = x.Customer.Name,
        //                x.Date,
        //                x.TotalWithTax,
        //                PaidAmount = x.Payments.Where(p => !p.IsDeleted).Sum(p => p.Amount)
        //            })
        //            .Where(x => x.CustomerId > 0) // تأكد أن العميل موجود
        //            .ToListAsync(cancellationToken);

        //        // Debug: طباعة البيانات للتأكد
        //        _logger.LogInformation("Found {Count} invoices for debt aging report", invoices.Count);
        //        foreach (var inv in invoices)
        //        {
        //            _logger.LogInformation("Invoice: CustomerId={CustomerId}, Total={Total}, Paid={Paid}, Remaining={Remaining}",
        //                inv.CustomerId, inv.TotalWithTax, inv.PaidAmount, inv.TotalWithTax - inv.PaidAmount);
        //        }

        //        var result = invoices
        //            .GroupBy(x => new { x.CustomerId, x.CustomerName })
        //            .Select(g =>
        //            {
        //                var aging = new DebtAgingCustomerDto
        //                {
        //                    CustomerId = g.Key.CustomerId,
        //                    CustomerName = g.Key.CustomerName
        //                };

        //                foreach (var inv in g)
        //                {
        //                    var remaining = inv.TotalWithTax - inv.PaidAmount;
        //                    if (remaining <= 0) continue;

        //                    var invoiceDate = inv.Date.HasValue ? inv.Date.Value : default(DateTime);

        //                    var days = (DateTime.Now - invoiceDate).Days;

        //                    if (days <= 30)
        //                        aging.Range0To30 += remaining;
        //                    else if (days <= 60)
        //                        aging.Range30To60 += remaining;
        //                    else if (days <= 90)
        //                        aging.Range60To90 += remaining;
        //                    else
        //                        aging.RangeOver90 += remaining;
        //                }

        //                return aging;
        //            })
        //            .Where(x => x.Total > 0)
        //            .ToList();

        //        var response = new GetDebtAgingResponse
        //        {
        //            FromDate = fromDate,
        //            ToDate = toDate,
        //            Customers = result,
        //            TotalAmount = result.Sum(x => x.Total)
        //        };

        //        return ApiResponse<GetDebtAgingResponse>.Success(AppErrors.Success, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Failed to generate debt aging report from {FromDate} to {ToDate}", fromDate, toDate);
        //        return ApiResponse<GetDebtAgingResponse>.Failure(AppErrors.TransactionFailed);
        //    }
        //}
    }
}
