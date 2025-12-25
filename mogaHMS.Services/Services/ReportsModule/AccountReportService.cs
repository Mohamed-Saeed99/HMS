using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule
{
    public class AccountReportService(IUnitOfWork unitOfWork, ILogger<AccountReportService> logger) : IAccountReportService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<AccountReportService> _logger = logger;

        public async Task<ApiResponse<IReadOnlyList<AccountReportResponse>>> GetAccountReportAsync(
            int accountId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var accountRepo = _unitOfWork.Repository<AccountTree>();
                var detailRepo = _unitOfWork.Repository<DailyRestrictionDetail>();

                var allAccounts = await accountRepo.Query().ToListAsync(cancellationToken);

                var account = allAccounts.FirstOrDefault(x => x.Id == accountId);
                if (account == null)
                    return ApiResponse<IReadOnlyList<AccountReportResponse>>.Failure(AppErrors.NotFound);

                List<int> GetDescendantIds(int parent)
                {
                    var result = new List<int>();
                    void Rec(int id)
                    {
                        result.Add(id);
                        var children = allAccounts.Where(a => a.ParentAccountId == id).Select(a => a.Id).ToList();
                        foreach (var c in children) Rec(c);
                    }
                    Rec(parent);
                    return result;
                }

                var directChildren = allAccounts.Where(a => a.ParentAccountId == accountId).ToList();

                var selectedDescendantIds = GetDescendantIds(accountId);

                var detailsBefore = await detailRepo
                    .Query(x => selectedDescendantIds.Contains(x.AccountId.GetValueOrDefault())
                                && (x.DailyRestriction.IsDeleted == false || x.DailyRestriction.IsDeleted == null)
                                && x.DailyRestriction.RestrictionDate < fromDate)
                    .Include(x => x.DailyRestriction)
                    .Include(x => x.Account)
                    .ToListAsync(cancellationToken);

                var detailsRange = await detailRepo
                    .Query(x => selectedDescendantIds.Contains(x.AccountId.GetValueOrDefault())
                                && (x.DailyRestriction.IsDeleted == false || x.DailyRestriction.IsDeleted == null)
                                && x.DailyRestriction.RestrictionDate >= fromDate
                                && x.DailyRestriction.RestrictionDate <= toDate)
                    .Include(x => x.DailyRestriction)
                    .Include(x => x.Account)
                    .OrderBy(x => x.DailyRestriction.RestrictionDate)
                    .ThenBy(x => x.DailyRestriction.RestrictionNumber)
                    .ToListAsync(cancellationToken);

                var reportList = new List<AccountReportResponse>();

                decimal openingBalanceAll = detailsBefore.Sum(d => (d.Debit - d.Credit)) ?? 0;

                reportList.Add(new AccountReportResponse
                {
                    DailyRestrictionNumber = "-",
                    DailyRestrictionDate = fromDate,
                    AccountId = accountId,
                    AccountName = account.NameAR ?? account.NameEN ?? "",
                    Description = "الرصيد السابق",
                    Debits = openingBalanceAll > 0 ? openingBalanceAll : 0,
                    Credits = openingBalanceAll < 0 ? -openingBalanceAll : 0,
                    Balance = openingBalanceAll
                });

                if (directChildren.Any())
                {
                    foreach (var child in directChildren)
                    {
                        var childDescIds = GetDescendantIds(child.Id);

                        decimal openingChild = detailsBefore
                            .Where(d => childDescIds.Contains(d.AccountId.GetValueOrDefault()))
                            .Sum(d => (d.Debit - d.Credit)) ?? 0;

                        decimal debitsInPeriod = detailsRange
                            .Where(d => childDescIds.Contains(d.AccountId.GetValueOrDefault()))
                            .Sum(d => d.Debit) ?? 0;

                        decimal creditsInPeriod = detailsRange
                            .Where(d => childDescIds.Contains(d.AccountId.GetValueOrDefault()))
                            .Sum(d => d.Credit) ?? 0;

                        decimal balanceChild = openingChild + (debitsInPeriod - creditsInPeriod);

                        reportList.Add(new AccountReportResponse
                        {
                            DailyRestrictionNumber = "-",
                            DailyRestrictionDate = fromDate,
                            AccountId = child.Id,
                            AccountName = child.NameAR ?? child.NameEN ?? "",
                            Description = "مجموع الحسابات تحت " + (child.NameAR ?? child.NameEN ?? ""),
                            Debits = debitsInPeriod,
                            Credits = creditsInPeriod,
                            Balance = balanceChild
                        });
                    }
                }
                else
                {
                    decimal runningBalance = openingBalanceAll;

                    foreach (var d in detailsRange)
                    {
                        runningBalance += d.Debit - d.Credit ?? 0;

                        reportList.Add(new AccountReportResponse
                        {
                            DailyRestrictionNumber = d.DailyRestriction.RestrictionNumber,
                            DailyRestrictionDate = d.DailyRestriction.RestrictionDate,
                            AccountId = d.AccountId,
                            AccountName = d.Account?.NameAR ?? d.Account?.NameEN ?? "",
                            Description = d.DailyRestriction.Description,
                            Debits = d.Debit,
                            Credits = d.Credit,
                            Balance = runningBalance,
                            DailyRestrictionId = d.DailyRestriction.Id,
                            From = d.From,
                            To = d.To
                        });
                    }
                }

                return ApiResponse<IReadOnlyList<AccountReportResponse>>.Success(AppErrors.Success, reportList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate account report for AccountId: {AccountId}, FromDate: {FromDate}, ToDate: {ToDate}", accountId, fromDate, toDate);
                return ApiResponse<IReadOnlyList<AccountReportResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<IReadOnlyList<TrialBalanceResponse>>> GetTrialBalanceAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var allAccounts = (await _unitOfWork.Repository<AccountTree>()
                    .GetAllAsync(cancellationToken)).ToList();

                var openingBalances = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(x => x.DailyRestriction.RestrictionDate < fromDate &&
                                x.Account != null &&
                                (x.DailyRestriction.IsDeleted == false || x.DailyRestriction.IsDeleted == null))
                    .GroupBy(d => d.Account.Id)
                    .Select(g => new
                    {
                        AccountId = g.Key,
                        OpeningBalance = g.Sum(x => x.Debit - x.Credit)
                    })
                    .ToDictionaryAsync(x => x.AccountId, x => x.OpeningBalance ?? 0m, cancellationToken);

                var periodDetails = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(x => x.DailyRestriction.RestrictionDate >= fromDate &&
                                x.DailyRestriction.RestrictionDate <= toDate &&
                                x.Account != null &&
                                (x.DailyRestriction.IsDeleted == false || x.DailyRestriction.IsDeleted == null))
                    .Include(x => x.DailyRestriction)
                    .Include(x => x.Account)
                    .ToListAsync(cancellationToken);

                var periodGrouped = periodDetails
                    .GroupBy(d => d.Account.Id)
                    .Select(g => new
                    {
                        AccountId = g.Key,
                        TotalDebit = g.Sum(x => x.Debit) ?? 0m,
                        TotalCredit = g.Sum(x => x.Credit) ?? 0m
                    })
                    .ToDictionary(x => x.AccountId, x => (x.TotalDebit, x.TotalCredit));

                var leafAccounts = allAccounts.Where(acc =>
                    !allAccounts.Any(child => child.ParentAccountId == acc.Id)).ToList();

                var responseList = new List<TrialBalanceResponse>();

                foreach (var acc in leafAccounts)
                {
                    var openingBalance = openingBalances.GetValueOrDefault(acc.Id);
                    var periodMovement = periodGrouped.GetValueOrDefault(acc.Id);

                    decimal openingDebit = openingBalance > 0 ? openingBalance : 0;
                    decimal openingCredit = openingBalance < 0 ? Math.Abs(openingBalance) : 0;

                    decimal totalDebit = periodMovement.TotalDebit;
                    decimal totalCredit = periodMovement.TotalCredit;

                    decimal finalBalance = openingBalance + totalDebit - totalCredit;
                    decimal finalDebit = finalBalance > 0 ? finalBalance : 0;
                    decimal finalCredit = finalBalance < 0 ? Math.Abs(finalBalance) : 0;

                    responseList.Add(new TrialBalanceResponse
                    {
                        AccountId = acc.Id,
                        AccountNumber = acc.AccountNumber,
                        AccountName = acc.NameAR,
                        OpeningDebit = openingDebit,
                        OpeningCredit = openingCredit,
                        TotalDebit = totalDebit,
                        TotalCredit = totalCredit,
                        BalanceDebit = finalDebit,
                        BalanceCredit = finalCredit,
                        //SubAccounts = new List<TrialBalanceResponse>()
                    });
                }

                var finalResult = responseList
                    .OrderBy(x => x.AccountNumber)
                    .ToList();

                return ApiResponse<IReadOnlyList<TrialBalanceResponse>>.Success(AppErrors.Success, finalResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate trial balance report between {FromDate} and {ToDate}", fromDate, toDate);
                return ApiResponse<IReadOnlyList<TrialBalanceResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<BalanceSheetResponse>> GetBalanceSheetAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(x =>
                                !x.DailyRestriction.IsDeleted &&
                                x.DailyRestriction.RestrictionDate >= fromDate &&
                                x.DailyRestriction.RestrictionDate <= toDate)
                    .Include(x => x.Account)
                    .ToListAsync(cancellationToken);

                var grouped = details
                    .Where(d => d.Account != null)
                    .GroupBy(d => new
                    {
                        d.Account.Id,
                        d.Account.AccountNumber,
                        d.Account.NameAR
                    })
                    .Select(g => new
                    {
                        g.Key.Id,
                        g.Key.AccountNumber,
                        g.Key.NameAR,
                        Debit = g.Sum(x => x.Debit) ?? 0m,
                        Credit = g.Sum(x => x.Credit) ?? 0m
                    })
                    .OrderBy(x => x.AccountNumber)
                    .ThenBy(x => x.NameAR)
                    .ToList();

                var response = new BalanceSheetResponse
                {
                    Assets = new BalanceSheetSection { SectionName = "الأصول" },
                    Liabilities = new BalanceSheetSection { SectionName = "الخصوم" },
                    Equity = new BalanceSheetSection { SectionName = "حقوق الملكية" }
                };

                foreach (var g in grouped)
                {
                    var category = ClassifyAccount(g.AccountNumber);

                    decimal balance = category switch
                    {
                        "Assets" => g.Debit - g.Credit,
                        "Liabilities" => g.Credit - g.Debit,
                        "Equity" => g.Credit - g.Debit,
                        _ => g.Debit - g.Credit
                    };

                    var item = new BalanceSheetAccountResponse
                    {
                        AccountId = g.Id,
                        AccountNumber = g.AccountNumber,
                        AccountName = g.NameAR,
                        Debit = g.Debit,
                        Credit = g.Credit,
                        Balance = balance
                    };

                    switch (category)
                    {
                        case "Assets":
                            response.Assets.Accounts.Add(item);
                            break;
                        case "Liabilities":
                            response.Liabilities.Accounts.Add(item);
                            break;
                        case "Equity":
                            response.Equity.Accounts.Add(item);
                            break;
                    }
                }

                response.Assets.TotalBalance = response.Assets.Accounts.Sum(a => a.Balance);
                response.Liabilities.TotalBalance = response.Liabilities.Accounts.Sum(a => a.Balance);
                response.Equity.TotalBalance = response.Equity.Accounts.Any()
                    ? response.Equity.Accounts.Sum(a => a.Balance)
                    : response.Assets.TotalBalance - response.Liabilities.TotalBalance;

                response.TotalAssets = response.Assets.TotalBalance;
                response.TotalLiabilitiesAndEquity = response.Liabilities.TotalBalance + response.Equity.TotalBalance;
                response.IsBalanced = Math.Round(response.TotalAssets, 2) == Math.Round(response.TotalLiabilitiesAndEquity, 2);

                response.BalanceMatchRatio = response.TotalLiabilitiesAndEquity == 0
                    ? 0
                    : Math.Round((response.TotalAssets / response.TotalLiabilitiesAndEquity) * 100, 2);

                return ApiResponse<BalanceSheetResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate balance sheet report between {FromDate} and {ToDate}", fromDate, toDate);
                return ApiResponse<BalanceSheetResponse>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<IncomeStatementReportResponse>> GetIncomeStatementAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(x => x.DailyRestriction.RestrictionDate >= fromDate &&
                                x.DailyRestriction.RestrictionDate <= toDate &&
                                (x.Account.AccountNumber.StartsWith("3") || x.Account.AccountNumber.StartsWith("4"))
                                && !x.Account.IsParent)
                    .Include(x => x.Account)
                    .Include(x => x.DailyRestriction)
                    .ToListAsync(cancellationToken);

                var report = new IncomeStatementReportResponse();

                var revenueAccounts = details
                    .Where(d => d.Account!.AccountNumber.StartsWith("3"))
                    .GroupBy(d => new { d.Account.Id, d.Account.AccountNumber, d.Account.NameAR })
                    .Select(g =>
                    {
                        decimal debit = g.Sum(x => x.Debit ?? 0);
                        decimal credit = g.Sum(x => x.Credit ?? 0);
                        decimal revenue = credit - debit;

                        return new IncomeStatementAccount
                        {
                            AccountNumber = g.Key.AccountNumber,
                            AccountName = g.Key.NameAR,
                            Debit = 0,
                            Credit = revenue > 0 ? revenue : 0,
                            Balance = revenue
                        };
                    })
                    .Where(a => a.Credit != 0)
                    .OrderBy(x => x.AccountNumber)
                    .ToList();

                var revenueGroup = new IncomeStatementGroup
                {
                    GroupName = "الإيرادات",
                    Accounts = revenueAccounts,
                    Total = revenueAccounts.Sum(a => a.Credit)
                };

                var expenseAccounts = details
                    .Where(d => d.Account!.AccountNumber.StartsWith("4"))
                    .GroupBy(d => new { d.Account.Id, d.Account.AccountNumber, d.Account.NameAR })
                    .Select(g =>
                    {
                        decimal debit = g.Sum(x => x.Debit ?? 0);
                        decimal credit = g.Sum(x => x.Credit ?? 0);

                        decimal expense = debit - credit;

                        decimal absoluteExpense = Math.Abs(expense);

                        return new IncomeStatementAccount
                        {
                            AccountNumber = g.Key.AccountNumber,
                            AccountName = g.Key.NameAR,
                            Debit = absoluteExpense,
                            Credit = 0,
                            Balance = -absoluteExpense
                        };
                    })
                    .Where(a => a.Debit != 0)
                    .OrderBy(x => x.AccountNumber)
                    .ToList();

                var expenseGroup = new IncomeStatementGroup
                {
                    GroupName = "المصروفات",
                    Accounts = expenseAccounts,
                    Total = expenseAccounts.Sum(a => a.Debit)
                };

                report.Groups.Add(revenueGroup);
                report.Groups.Add(expenseGroup);

                report.TotalRevenue = revenueGroup.Total;
                report.TotalExpenses = expenseGroup.Total;
                report.NetProfit = report.TotalRevenue - report.TotalExpenses ?? 0;
                report.ProfitMargin = report.TotalRevenue.HasValue && report.TotalRevenue.Value != 0
                    ? $"{Math.Round((report.NetProfit / report.TotalRevenue.Value) * 100, 2)}%"
                    : "0%";

                return ApiResponse<IncomeStatementReportResponse>.Success(AppErrors.Success, report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate income statement report between {FromDate} and {ToDate}", fromDate, toDate);
                return ApiResponse<IncomeStatementReportResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<FinancialAnalysisResponse>> GetFinancialAnalysisAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(d =>
                                !d.DailyRestriction.IsDeleted &&
                                d.DailyRestriction.RestrictionDate >= fromDate &&
                                d.DailyRestriction.RestrictionDate <= toDate)
                    .Include(d => d.Account)
                    .ToListAsync(cancellationToken);

                var validDetails = details.Where(d => d.Account != null).ToList();

                char? firstChar(string? accNo)
                {
                    if (string.IsNullOrWhiteSpace(accNo)) return null;
                    var t = accNo.Trim();
                    return t.Length > 0 ? (char?)t[0] : null;
                }

                var perAccount = validDetails
                    .GroupBy(d => new { d.Account!.Id, d.Account.AccountNumber, d.Account.NameAR })
                    .Select(g => new
                    {
                        AccountId = g.Key.Id,
                        AccountNumber = g.Key.AccountNumber ?? string.Empty,
                        AccountName = g.Key.NameAR ?? string.Empty,
                        Debit = g.Sum(x => x.Debit ?? 0),
                        Credit = g.Sum(x => x.Credit ?? 0)
                    })
                    .ToList();

                decimal totalRevenue = 0;
                decimal totalExpenses = 0;
                decimal totalAssets = 0;
                decimal totalLiabilities = 0;
                decimal inventoryTotal = 0;
                bool inventoryFound = false;

                foreach (var acc in perAccount)
                {
                    var fc = firstChar(acc.AccountNumber);
                    switch (fc)
                    {
                        case '1': // Assets
                            totalAssets += acc.Debit - acc.Credit;
                            break;
                        case '2': // Liabilities
                            totalLiabilities += acc.Credit - acc.Debit;
                            break;
                        case '3': // Revenues
                            totalRevenue += acc.Credit - acc.Debit;
                            break;
                        case '4': // Expenses
                            totalExpenses += acc.Debit - acc.Credit;
                            break;
                        default:
                            break;
                    }

                    if (!inventoryFound)
                    {
                        var nameLower = (acc.AccountName ?? string.Empty).ToLowerInvariant();
                        if (nameLower.Contains("مخزون") || nameLower.Contains("مخزن") || nameLower.Contains("stock"))
                        {
                            inventoryFound = true;
                            inventoryTotal += acc.Debit - acc.Credit;
                        }
                    }
                }

                totalRevenue = Math.Abs(totalRevenue);
                totalExpenses = Math.Abs(totalExpenses);
                totalAssets = Math.Abs(totalAssets);
                totalLiabilities = Math.Abs(totalLiabilities);
                inventoryTotal = Math.Abs(inventoryTotal);

                decimal totalEquity = totalAssets - totalLiabilities;
                bool isApproximate = true;

                var currentAssetAccounts = perAccount.Where(a => a.AccountNumber.StartsWith("10") || a.AccountNumber.StartsWith("11")).ToList();
                decimal currentAssets = currentAssetAccounts.Any() ? currentAssetAccounts.Sum(a => a.Debit - a.Credit) : totalAssets;

                var currentLiabilityAccounts = perAccount.Where(a => a.AccountNumber.StartsWith("20") || a.AccountNumber.StartsWith("21")).ToList();
                decimal currentLiabilities = currentLiabilityAccounts.Any() ? currentLiabilityAccounts.Sum(a => a.Credit - a.Debit) : totalLiabilities;

                if (!currentAssetAccounts.Any() || !currentLiabilityAccounts.Any())
                    isApproximate = true;
                else
                    isApproximate = false;

                decimal netProfit = totalRevenue - totalExpenses;
                decimal SafeDiv(decimal num, decimal den) => den == 0 ? 0 : num / den;

                var result = new FinancialAnalysisResponse
                {
                    TotalRevenue = Math.Round(totalRevenue, 2),
                    TotalExpenses = Math.Round(totalExpenses, 2),
                    NetProfit = Math.Round(netProfit, 2),
                    TotalAssets = Math.Round(totalAssets, 2),
                    TotalLiabilities = Math.Round(totalLiabilities, 2),
                    TotalEquity = Math.Round(totalEquity, 2),
                    CurrentAssets = Math.Round(currentAssets, 2),
                    CurrentLiabilities = Math.Round(currentLiabilities, 2),
                    Inventory = Math.Round(inventoryTotal, 2),
                    NetProfitMargin = Math.Round(SafeDiv(netProfit, totalRevenue) * 100, 2),
                    ReturnOnAssets = Math.Round(SafeDiv(netProfit, totalAssets) * 100, 2),
                    DebtToEquityRatio = Math.Round(SafeDiv(totalLiabilities, totalEquity), 4),
                    CurrentRatio = Math.Round(SafeDiv(currentAssets, currentLiabilities), 4),
                    QuickRatio = Math.Round(SafeDiv(currentAssets - inventoryTotal, currentLiabilities), 4),
                    IsApproximate = isApproximate,
                    Notes = new List<string>()
                };

                if (isApproximate)
                    result.Notes.Add("Ratios are approximate due to missing explicit current account classification.");
                if (inventoryTotal == 0)
                    result.Notes.Add("Inventory not detected automatically; consider tagging inventory accounts.");
                if (Math.Abs(totalEquity) < 0.01M)
                    result.Notes.Add("Equity derived as Assets - Liabilities; consider defining equity accounts explicitly.");

                return ApiResponse<FinancialAnalysisResponse>.Success(AppErrors.Success, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate financial analysis report between {FromDate} and {ToDate}", fromDate, toDate);
                return ApiResponse<FinancialAnalysisResponse>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<CashFlowReportResponse>> GetCashFlowReportAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var entries = await _unitOfWork.Repository<DailyRestrictionDetail>()
                                .Query(x => (fromDate == null || x.DailyRestriction.RestrictionDate >= fromDate) &&
                                            (toDate == null || x.DailyRestriction.RestrictionDate <= toDate) &&
                                            x.Account != null)
                                .Include(x => x.Account)
                                .ToListAsync(cancellationToken);

                var result = new CashFlowReportResponse();

                result.OperatingActivities = entries
                    .Where(e => e.Account.AccountNumber.StartsWith("3") || e.Account.AccountNumber.StartsWith("4"))
                    .Sum(e => e.Debit - e.Credit);

                result.InvestingActivities = entries
                    .Where(e => e.Account.AccountNumber.StartsWith("1"))
                    .Sum(e => e.Debit - e.Credit);

                result.FinancingActivities = entries
                    .Where(e => e.Account.AccountNumber.StartsWith("2"))
                    .Sum(e => e.Debit - e.Credit);

                return ApiResponse<CashFlowReportResponse>.Success(AppErrors.Success, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate cash flow report between {FromDate} and {ToDate}", fromDate, toDate);
                return ApiResponse<CashFlowReportResponse>.Failure(AppErrors.TransactionFailed);
            }
        }



        //public async Task<ApiResponse<CompanyPerformanceResponse>> GetCompanyPerformanceAsync(
        //    DateTime fromDate,
        //    DateTime toDate,
        //    CancellationToken cancellationToken = default)
        //{

        //    var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
        //        .Query(d => !d.DailyRestriction.IsDeleted &&
        //                    d.Account != null &&
        //                    d.DailyRestriction.RestrictionDate.HasValue &&
        //                    d.DailyRestriction.RestrictionDate.Value >= fromDate &&
        //                    d.DailyRestriction.RestrictionDate.Value <= toDate)
        //        .Include(d => d.Account)
        //        .Include(d => d.DailyRestriction)
        //        .ToListAsync(cancellationToken);


        //    var monthlyData = details
        //        .GroupBy(d => new { d.DailyRestriction!.RestrictionDate!.Value.Year, d.DailyRestriction!.RestrictionDate!.Value.Month })
        //        .ToDictionary(
        //            g => $"{g.Key.Year}-{g.Key.Month:D2}",
        //            g => new
        //            {
        //                Revenue = g.Where(d => d.Account.AccountNumber.StartsWith("3"))
        //                           .Select(d => (d.Credit ?? 0m) - (d.Debit ?? 0m))
        //                           .Where(x => x != 0)
        //                           .Sum(),
        //                Expenses = g.Where(d => d.Account.AccountNumber.StartsWith("4"))
        //                            .Select(d => Math.Abs((d.Debit ?? 0m) - (d.Credit ?? 0m)))
        //                            .Where(x => x != 0)
        //                            .Sum()
        //            });

        //    var analysisList = monthlyData.Select(kvp => new RevenueExpenseDto
        //    {
        //        Month = kvp.Key,
        //        Revenue = Math.Round(kvp.Value.Revenue, 2),
        //        Expenses = Math.Round(kvp.Value.Expenses, 2),
        //        Profit = Math.Round(kvp.Value.Revenue - kvp.Value.Expenses, 2)
        //    }).ToList();

        //    decimal totalRevenue = monthlyData.Sum(x => x.Value.Revenue);
        //    decimal totalExpenses = monthlyData.Sum(x => x.Value.Expenses);
        //    decimal netProfit = totalRevenue - totalExpenses;

        //    var invoices = await _unitOfWork.Repository<Invoice>()
        //        .Query(x => x.Date >= fromDate && x.Date <= toDate && !x.IsDeleted)
        //        .Include(x => x.Items).ThenInclude(i => i.Item)
        //        .Include(x => x.Payments)
        //        .ToListAsync(cancellationToken);

        //    decimal totalCOGS = invoices
        //        .SelectMany(i => i.Items ?? Enumerable.Empty<InvoiceItem>())
        //        .Where(it => it.Item != null)
        //        .Sum(it => it.Item!.AverageCost * it.Quantity);

        //    decimal grossProfit = totalRevenue - totalCOGS;

        //    decimal grossMargin = totalRevenue == 0 ? 0 : (grossProfit / totalRevenue) * 100;
        //    decimal netProfitMargin = totalRevenue == 0 ? 0 : (netProfit / totalRevenue) * 100;
        //    decimal roi = totalExpenses == 0 ? 0 : (netProfit / totalExpenses) * 100;
        //    decimal expenseToRevenueRatio = totalRevenue == 0 ? 0 : (totalExpenses / totalRevenue) * 100;

        //    decimal collectedAmount = invoices.Sum(p => p.PaidAmount);
        //    decimal totalInvoiceAmount = invoices.Sum(i => i.TotalWithTax);
        //    decimal collectionRate = totalInvoiceAmount == 0 ? 0 : (collectedAmount / totalInvoiceAmount) * 100;

        //    decimal operatingCashFlow = totalRevenue - totalExpenses;
        //    decimal cashFlowEfficiency = totalRevenue == 0 ? 0 : (operatingCashFlow / totalRevenue) * 100;
        //    decimal inventoryTurnover = totalCOGS == 0 ? 0 : totalCOGS / (await CalculateAverageInventoryAsync(fromDate, toDate, cancellationToken));

        //    var (currentRatio, investingCF, financingCF) = await CalculateApproximateFinancialRatios(fromDate, toDate, cancellationToken);

        //    var cashFlowSummary = new CashFlowSummaryDto
        //    {
        //        Operating = Math.Round(operatingCashFlow, 2),
        //        Investing = investingCF,
        //        Financing = financingCF,
        //        NetCashFlow = Math.Round(operatingCashFlow + investingCF + financingCF, 2)
        //    };

        //    var performanceInsights = new List<string>();
        //    if (netProfitMargin < 0)
        //        performanceInsights.Add($"الربحية سلبية ({Math.Round(netProfitMargin, 2)}%)، سبب الخسارة الرئيسي هو ارتفاع المصروفات التشغيلية مقارنة بالإيرادات.");
        //    else if (netProfitMargin < 20)
        //        performanceInsights.Add($"الربحية منخفضة ({Math.Round(netProfitMargin, 2)}%)، يجب مراقبة المصروفات وتحسين كفاءة التشغيل.");
        //    else
        //        performanceInsights.Add($"الربحية جيدة ({Math.Round(netProfitMargin, 2)}%)، الشركة تعمل بكفاءة.");

        //    performanceInsights.Add($"الهامش الإجمالي {Math.Round(grossMargin, 2)}%، ويظهر تأثير تكلفة البضاعة المباعة على الربح الإجمالي.");
        //    performanceInsights.Add($"معدل دوران المخزون {Math.Round(inventoryTurnover, 2)} مرة، ومعدل التحصيل {Math.Round(collectionRate, 2)}%.");
        //    performanceInsights.Add($"نسبة المصروفات إلى الإيرادات {Math.Round(expenseToRevenueRatio, 2)}%، يجب التحكم في المصروفات لتحسين الربحية.");

        //    var response = new CompanyPerformanceResponse
        //    {
        //        MonthlyRevenue = monthlyData.ToDictionary(x => x.Key, x => Math.Round(x.Value.Revenue, 2)),
        //        MonthlyExpenses = monthlyData.ToDictionary(x => x.Key, x => Math.Round(x.Value.Expenses, 2)),
        //        MonthlyProfit = monthlyData.ToDictionary(x => x.Key, x => Math.Round(x.Value.Revenue - x.Value.Expenses, 2)),

        //        RevenueExpensesAnalysis = analysisList,

        //        FinancialSummary = new FinancialSummaryDto
        //        {
        //            Period = $"{fromDate:MM/dd/yyyy} إلى {toDate:MM/dd/yyyy}",
        //            TotalRevenue = Math.Round(totalRevenue, 2),
        //            TotalExpenses = Math.Round(totalExpenses, 2),
        //            NetProfit = Math.Round(netProfit, 2),
        //            NetProfitMargin = Math.Round(netProfitMargin, 2)
        //        },

        //        FinancialRatios = new FinancialRatiosDto
        //        {
        //            GrossMargin = Math.Round(grossMargin, 2),
        //            NetProfitMargin = Math.Round(netProfitMargin, 2),
        //            ROI = Math.Round(roi, 2),
        //            CurrentRatio = currentRatio,
        //            CashFlowEfficiency = Math.Round(cashFlowEfficiency, 2)
        //        },

        //        OperationalIndicators = new OperationalIndicatorsDto
        //        {
        //            InventoryTurnover = Math.Round(inventoryTurnover, 2),
        //            CollectionRate = Math.Round(collectionRate, 2),
        //            ExpenseToRevenueRatio = Math.Round(expenseToRevenueRatio, 2)
        //        },

        //        CashFlowSummary = cashFlowSummary,
        //        PerformanceInsights = performanceInsights
        //    };

        //    return ApiResponse<CompanyPerformanceResponse>.Success(AppErrors.Success, response);
        //}



        private async Task<decimal> CalculateAverageInventoryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var items = await _unitOfWork.Repository<Item>()
                .Query(x => !x.IsDeleted)
                .Select(x => x.CurrentBalance)
                .ToListAsync(cancellationToken);

            if (!items.Any()) return 0m;

            return (decimal)items.Average(x => (double)x);
        }

        private async Task<(decimal CurrentRatio, decimal InvestingCF, decimal FinancingCF)> CalculateApproximateFinancialRatios(
            DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(x => x.DailyRestriction.RestrictionDate >= fromDate &&
                            x.DailyRestriction.RestrictionDate <= toDate)
                .Include(x => x.Account)
                .ToListAsync(cancellationToken);

            decimal currentAssets = 0m;
            decimal currentLiabilities = 0m;
            decimal investingCF = 0m;
            decimal financingCF = 0m;

            foreach (var d in details.Where(d => d.Account != null))
            {
                string acc = d.Account.AccountNumber;
                decimal balance = (d.Debit ?? 0m) - (d.Credit ?? 0m);

                if (acc.StartsWith("10201") || acc.StartsWith("10202") || acc.StartsWith("10203") || acc.StartsWith("10204") || acc.StartsWith("10205"))
                    currentAssets += balance;

                else if (acc.StartsWith("20101") || acc.StartsWith("20103") || acc.StartsWith("20104"))
                    currentLiabilities += Math.Abs(balance);

                else if (acc.StartsWith("10101") || acc.StartsWith("10102") || acc.StartsWith("10103") || acc.StartsWith("10104") || acc.StartsWith("10105") || acc.StartsWith("10106"))
                    investingCF += balance;

                else if (acc.StartsWith("20201") || acc.StartsWith("20301"))
                    financingCF += balance;
            }

            decimal currentRatio = currentLiabilities == 0 ? 0 : currentAssets / currentLiabilities;
            return (Math.Round(currentRatio, 2), Math.Round(investingCF, 2), Math.Round(financingCF, 2));
        }
        public async Task<decimal> GetTotalRevenuesAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var revenueDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("3"))
                .Select(d => (d.Credit ?? 0m) - (d.Debit ?? 0m))
                .Where(amount => amount != 0);

            return revenueDetails.Sum();
        }
        public async Task<decimal> GetTotalExpensesAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var expenseDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("4"))
                .Select(d => Math.Abs((d.Debit ?? 0m) - (d.Credit ?? 0m)))
                .Where(amount => amount != 0);

            return expenseDetails.Sum();
        }




        // ----------------------------------
        // HELPER METHODS
        // ----------------------------------
        private string ClassifyAccount(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return "Unknown";

            char firstDigit = accountNumber.Trim()[0];

            return firstDigit switch
            {
                '1' => "Assets",
                '2' => "Liabilities",
                '3' => "Expenses",
                '4' => "Revenues",
                _ => "Unknown"
            };
        }

        public async Task<ApiResponse<IReadOnlyList<TrialBalanceResponseV2>>> GetTrialBalanceAsyncV2(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                // Fetch all DailyRestrictionDetails within the date range
                var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(x => x.DailyRestriction.RestrictionDate >= fromDate &&
                                x.DailyRestriction.RestrictionDate <= toDate &&
                                x.Account != null)
                    .Include(x => x.DailyRestriction)
                    .Include(x => x.Account)
                    .ToListAsync(cancellationToken);

                // Group by Account and calculate totals
                var grouped = details
                    .GroupBy(d => new { d.Account.Id, d.Account.AccountNumber, d.Account.NameAR, d.Account.ParentAccountId })
                    .Select(g => new
                    {
                        g.Key.Id,
                        g.Key.AccountNumber,
                        g.Key.NameAR,
                        g.Key.ParentAccountId,
                        TotalDebit = g.Sum(x => x.Debit),
                        TotalCredit = g.Sum(x => x.Credit)
                    })
                    .ToList();

                // Fetch all accounts
                var allAccounts = await _unitOfWork.Repository<AccountTree>()
                    .GetAllAsync(cancellationToken);

                // Create response lookup dictionary
                var responseLookup = allAccounts.Select(acc =>
                {
                    var movement = grouped.FirstOrDefault(x => x.Id == acc.Id);
                    var totalDebit = movement?.TotalDebit ?? 0;
                    var totalCredit = movement?.TotalCredit ?? 0;

                    // حساب الأرصدة: الفرق بين المدين والدائن
                    var balance = totalDebit - totalCredit;

                    return new TrialBalanceResponseV2
                    {
                        AccountId = acc.Id,
                        AccountNumber = acc.AccountNumber,
                        AccountName = acc.NameAR,

                        // المجاميع
                        TotalDebit = totalDebit,
                        TotalCredit = totalCredit,

                        // الأرصدة
                        BalanceDebit = balance > 0 ? balance : 0,   // لو موجب يبقى رصيد مدين
                        BalanceCredit = balance < 0 ? Math.Abs(balance) : 0,  // لو سالب يبقى رصيد دائن

                        SubAccounts = new List<TrialBalanceResponseV2>()
                    };
                }).ToDictionary(x => x.AccountId, x => x);

                // Build hierarchy
                List<TrialBalanceResponseV2> roots = new();
                foreach (var acc in allAccounts)
                {
                    if (acc.ParentAccountId.HasValue && responseLookup.ContainsKey(acc.ParentAccountId.Value))
                    {
                        responseLookup[acc.ParentAccountId.Value].SubAccounts.Add(responseLookup[acc.Id]);
                    }
                    else
                    {
                        roots.Add(responseLookup[acc.Id]);
                    }
                }

                // Recursive function to compute parent totals
                void ComputeTotals(TrialBalanceResponseV2 node)
                {
                    foreach (var child in node.SubAccounts)
                    {
                        ComputeTotals(child);

                        // جمع المجاميع
                        node.TotalDebit += child.TotalDebit;
                        node.TotalCredit += child.TotalCredit;

                        // جمع الأرصدة
                        node.BalanceDebit += child.BalanceDebit;
                        node.BalanceCredit += child.BalanceCredit;
                    }
                }

                // Compute totals for all roots
                foreach (var root in roots)
                    ComputeTotals(root);

                return ApiResponse<IReadOnlyList<TrialBalanceResponseV2>>.Success(AppErrors.Success, roots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate trial balance report between {FromDate} and {ToDate}", fromDate, toDate);
                return ApiResponse<IReadOnlyList<TrialBalanceResponseV2>>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
