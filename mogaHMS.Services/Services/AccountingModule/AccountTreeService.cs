using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.AccountTree;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Services.Specifications;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class AccountTreeService : IAccountTreeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AccountTreeService> _logger;

        public AccountTreeService(IUnitOfWork unitOfWork, ILogger<AccountTreeService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<AccountTreeResponse>> CreateAsync(AccountTreeRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var parentAccount = request.ParentAccountId.HasValue
                    ? await _unitOfWork.Repository<AccountTree>().GetByIdAsync(request.ParentAccountId.Value, cancellationToken)
                    : null;

                if (parentAccount != null && !parentAccount.IsParent)
                {
                    parentAccount.IsParent = true;
                    _unitOfWork.Repository<AccountTree>().Update(parentAccount);
                }

                AccountTypes accountType;
                if (!Enum.TryParse<AccountTypes>(request.AccountType, true, out accountType))
                {
                    return ApiResponse<AccountTreeResponse>.Failure(new ErrorModel("نوع الحساب غير صحيح", AppStatusCode.Failed));
                }

                var numberResult = await GenerateAccountNumberAsync(request.ParentAccountId, cancellationToken);

                var newAccount = new AccountTree
                {
                    AccountNumber = numberResult.Result,
                    ParentAccountId = request.ParentAccountId,
                    AccountType = accountType,
                    AccountLevel = parentAccount != null ? parentAccount.AccountLevel + 1 : 1,
                    IsParent = request.IsParent,
                    IsActive = request.IsActive,
                    NameAR = request.NameAR,
                    NameEN = request.NameEN ?? request.NameAR,
                    AllowPosting = request.AllowPosting,
                    AccountNature = request.AccountNature,
                    CostCenterId = request.CostCenterId,
                    PreDebit = request.PreDebit,
                    PreCredit = request.PreCredit
                };

                await _unitOfWork.Repository<AccountTree>().AddAsync(newAccount, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var response = await MapToResponseAsync(newAccount, cancellationToken);
                return ApiResponse<AccountTreeResponse>.Success(AppErrors.AddSuccess, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating account");
                return ApiResponse<AccountTreeResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<AccountTreeResponse>> UpdateAsync(int id, AccountTreeRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var account = await _unitOfWork.Repository<AccountTree>().GetByIdAsync(id, cancellationToken);
                if (account == null)
                    return ApiResponse<AccountTreeResponse>.Failure(AppErrors.NotFound);
                AccountTypes accountType;
                if (!Enum.TryParse<AccountTypes>(request.AccountType, true, out accountType))
                {
                    return ApiResponse<AccountTreeResponse>.Failure(new ErrorModel("نوع الحساب غير صحيح", AppStatusCode.Failed));
                }


                AccountTree? parentAccount = null;
                if (request.ParentAccountId.HasValue)
                {
                    parentAccount = await _unitOfWork.Repository<AccountTree>()
                        .GetByIdAsync(request.ParentAccountId.Value, cancellationToken);

                    if (parentAccount == null)
                        return ApiResponse<AccountTreeResponse>.Failure(new ErrorModel("الحساب الأب غير موجود.", AppStatusCode.NotFound));

                    if (parentAccount.Id == id)
                        return ApiResponse<AccountTreeResponse>.Failure(new ErrorModel("لا يمكن أن يكون الحساب أبًا لنفسه.", AppStatusCode.Failed));

                    if (!parentAccount.IsParent)
                    {
                        parentAccount.IsParent = true;
                        _unitOfWork.Repository<AccountTree>().Update(parentAccount);
                    }
                }

                account.IsParent = request.IsParent;
                account.ParentAccountId = request.ParentAccountId;
                account.AccountType = accountType;
                account.AccountLevel = parentAccount != null ? parentAccount.AccountLevel + 1 : 1;
                account.IsActive = request.IsActive;
                account.NameAR = request.NameAR;
                account.NameEN = request.NameEN ?? request.NameAR;
                account.AllowPosting = request.AllowPosting;
                account.AccountNature = request.AccountNature;
                account.CostCenterId = request.CostCenterId;
                account.PreDebit = request.PreDebit;
                account.PreCredit = request.PreCredit;

                if (account.ParentAccountId != request.ParentAccountId)
                {
                    var numberResult = await GenerateAccountNumberAsync(request.ParentAccountId, cancellationToken);
                    if (numberResult.IsSuccess)
                        account.AccountNumber = numberResult.Result;
                }

                _unitOfWork.Repository<AccountTree>().Update(account);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var response = await MapToResponseAsync(account, cancellationToken);
                return ApiResponse<AccountTreeResponse>.Success(AppErrors.UpdateSuccess, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account {Id}", id);
                return ApiResponse<AccountTreeResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var account = await _unitOfWork.Repository<AccountTree>().GetByIdAsync(id, cancellationToken);
                if (account == null)
                    return ApiResponse<bool>.Failure(AppErrors.NotFound);

                _unitOfWork.Repository<AccountTree>().Remove(account);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<bool>.Success(AppErrors.DeleteSuccess, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account {Id}", id);
                return ApiResponse<bool>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<AccountTreeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new AccountTreeSpecification(id);

                var account = await _unitOfWork.Repository<AccountTree>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (account == null)
                    return ApiResponse<AccountTreeResponse>.Failure(AppErrors.NotFound);

                var response = await MapToResponseAsync(account, cancellationToken);
                return ApiResponse<AccountTreeResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching account {Id}", id);
                return ApiResponse<AccountTreeResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<List<AccountTreeResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new AccountTreeSpecification(request, asNoTracking: true);
                var accounts = await _unitOfWork.Repository<AccountTree>().ListAsync(spec, cancellationToken);

                var result = new List<AccountTreeResponse>();
                foreach (var acc in accounts)
                    result.Add(await MapToResponseAsync(acc, cancellationToken));

                return ApiResponse<List<AccountTreeResponse>>.Success(AppErrors.Success, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching account tree list");
                return ApiResponse<List<AccountTreeResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }
        //public async Task<ApiResponse<List<AccountTypeResponse>>> GetAccountTypesAsync(CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var request = new SearchRequest();
        //        var spec = new AccountTypeSpecification(request, asNoTracking: true);
        //        var accountTypes = await _unitOfWork.Repository<AccountType>().ListAsync(spec, cancellationToken);

        //        var result = accountTypes.Select(a => new AccountTypeResponse
        //        {
        //            Id = a.Id,
        //            NameAR = a.NameAR,
        //            NameEN = a.NameEN
        //        }).ToList();

        //        return ApiResponse<List<AccountTypeResponse>>.Success(AppErrors.Success , result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching account types");
        //        return ApiResponse<List<AccountTypeResponse>>.Failure(AppErrors.TransactionFailed);
        //    }
        //}

        public async Task<ApiResponse<List<AccountTreeResponse>>> GetHierarchicalAsync(string? searchText = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new AccountTreeSpecification(searchText);
                var accounts = await _unitOfWork.Repository<AccountTree>().GetAllAsync(cancellationToken);

                var responses = accounts.Select(a => new AccountTreeResponse
                {
                    Id = a.Id,
                    ParentAccountId = a.ParentAccountId,
                    ParentAccountName = a.ParentAccount?.NameAR ?? a.ParentAccount?.NameEN ?? "لا يوجد",
                    AccountNumber = a.AccountNumber,
                    AccountLevel = a.AccountLevel,
                    AccountType = a.AccountType.ToString(),
                    CostCenterId = a.CostCenterId,
                    NameAR = a.NameAR,
                    NameEN = a.NameEN,
                    PreCredit = a.PreCredit,
                    PreDebit = a.PreDebit,
                    IsActive = a.IsActive,
                    AllowPosting = a.AllowPosting,
                    IsParent = a.IsParent,
                    AccountNature = a.AccountNature,
                    Children = new List<AccountTreeResponse>(),
                    CostCenterName = a.CostCenterTree?.NameAR,

                }).ToList();

                var lookup = responses.ToDictionary(x => x.Id, x => x);
                var roots = new List<AccountTreeResponse>();

                foreach (var acc in responses)
                {
                    if (acc.ParentAccountId.HasValue && lookup.ContainsKey(acc.ParentAccountId.Value))
                        lookup[acc.ParentAccountId.Value].Children.Add(acc);
                    else
                        roots.Add(acc);
                }

                return ApiResponse<List<AccountTreeResponse>>.Success(AppErrors.Success, roots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching hierarchical account tree");
                return ApiResponse<List<AccountTreeResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> ImportAccountTreeFromExcel(Stream excelFile, CancellationToken cancellationToken)
        {
            try
            {
                using var package = new ExcelPackage(excelFile);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null || worksheet.Dimension == null)
                    return ApiResponse<string>.Failure(new ErrorModel("ملف Excel فارغ أو غير صالح", AppStatusCode.Failed));

                var rowCount = worksheet.Dimension.Rows;
                if (rowCount < 2)
                    return ApiResponse<string>.Failure(new ErrorModel("لا توجد بيانات في الملف", AppStatusCode.Failed));

                var rawAccounts = new List<(string AccountNumber, string NameAR, string? NameEN, string? ParentNumber,
                    int AccountLevel, string AccountType, bool IsParent, bool AllowPosting, string AccountNature,
                    bool IsActive, bool IsDeleted, int? CostCenterId, double? PreDebit, double? PreCredit)>();

                for (int row = 2; row <= rowCount; row++)
                {
                    var accNumber = worksheet.Cells[row, 2].Text?.Trim();
                    var nameAR = worksheet.Cells[row, 6].Text?.Trim();

                    if (string.IsNullOrWhiteSpace(accNumber) || string.IsNullOrWhiteSpace(nameAR))
                        continue;

                    string? parentNumber = null;
                    if (accNumber.Length > 1)
                        parentNumber = accNumber[..^2];

                    rawAccounts.Add((
                        accNumber,
                        nameAR,
                        worksheet.Cells[row, 7].Text?.Trim(),
                        parentNumber,
                        int.TryParse(worksheet.Cells[row, 4].Text, out var lvl) ? lvl : 1,
                        worksheet.Cells[row, 5].Text?.Trim() ?? "ListFinancialCenters",
                        bool.TryParse(worksheet.Cells[row, 8].Text, out var isp) && isp,
                        bool.TryParse(worksheet.Cells[row, 9].Text, out var allow) && allow,
                        worksheet.Cells[row, 10].Text?.Trim() ?? "Debit",
                        !bool.TryParse(worksheet.Cells[row, 11].Text, out var active) || active,
                        bool.TryParse(worksheet.Cells[row, 12].Text, out var del) && del,
                        int.TryParse(worksheet.Cells[row, 13].Text, out var cc) ? cc : (int?)null,
                        double.TryParse(worksheet.Cells[row, 14].Text, out var debit) ? debit : 0,
                        double.TryParse(worksheet.Cells[row, 15].Text, out var credit) ? credit : 0
                    ));
                }

                rawAccounts = rawAccounts
                    .OrderBy(a => a.AccountNumber.Length)
                    .ThenBy(a => a.AccountNumber)
                    .ToList();

                var createdAccounts = new Dictionary<string, int>();
                var failedAccounts = new List<string>();

                foreach (var acc in rawAccounts)
                {
                    int? parentId = null;

                    if (!string.IsNullOrWhiteSpace(acc.ParentNumber) &&
                        createdAccounts.TryGetValue(acc.ParentNumber, out var pid))
                        parentId = pid;

                    var request = new AccountTreeRequest
                    {
                        NameAR = acc.NameAR,
                        NameEN = acc.NameEN,
                        ParentAccountId = parentId,
                        AccountLevel = acc.AccountLevel,
                        AccountType = acc.AccountType,
                        IsParent = acc.IsParent,
                        AllowPosting = acc.AllowPosting,
                        AccountNature = Enum.TryParse<AccountNature>(acc.AccountNature, true, out var natureEnum)
                            ? natureEnum
                            : AccountNature.Debit,
                        IsActive = acc.IsActive,
                        CostCenterId = acc.CostCenterId,
                        PreDebit = acc.PreDebit,
                        PreCredit = acc.PreCredit
                    };

                    var result = await CreateAsync(request, cancellationToken);

                    if (result.IsSuccess)
                        createdAccounts[acc.AccountNumber] = result.Result.Id;
                    else
                        failedAccounts.Add(acc.AccountNumber);
                }

                if (failedAccounts.Any())
                {
                    return ApiResponse<string>.Failure(new ErrorModel(
                        $"تمت إضافة {createdAccounts.Count} حساب، لكن فشل {failedAccounts.Count} بسبب غياب حسابات الأب: {string.Join(", ", failedAccounts)}",
                        AppStatusCode.Failed));
                }

                return ApiResponse<string>.Success(AppErrors.AddSuccess, $"{createdAccounts.Count} حساب تم رفعهم بنجاح.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing account tree");
                return ApiResponse<string>.Failure(new ErrorModel($"حدث خطأ: {ex.Message}", AppStatusCode.Failed));
            }
        }


        public async Task<ApiResponse<string>> GenerateAccountNumberAsync(int? parentAccountId, CancellationToken cancellationToken = default)
        {
            try
            {
                string accountNumber;

                if (!parentAccountId.HasValue)
                {
                    var maxParent = await _unitOfWork.Repository<AccountTree>()
                        .Query(a => a.ParentAccountId == null)
                        .MaxAsync(a => (int?)Convert.ToInt32(a.AccountNumber), cancellationToken) ?? 0;

                    accountNumber = (maxParent + 1).ToString();
                }
                else
                {
                    var parent = await _unitOfWork.Repository<AccountTree>().GetByIdAsync(parentAccountId.Value, cancellationToken);
                    if (parent == null)
                        return ApiResponse<string>.Failure(new ErrorModel("Parent account not found", AppStatusCode.NotFound));

                    var maxChild = await _unitOfWork.Repository<AccountTree>()
                        .Query(a => a.ParentAccountId == parentAccountId)
                        .MaxAsync(a => (int?)Convert.ToInt32(a.AccountNumber.Substring(parent.AccountNumber.Length)), cancellationToken) ?? 0;

                    accountNumber = $"{parent.AccountNumber}{(maxChild + 1):D2}";
                }

                return ApiResponse<string>.Success(AppErrors.Success, accountNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating account number");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task<AccountTreeResponse> MapToResponseAsync(AccountTree acc, CancellationToken cancellationToken)
        {
            return new AccountTreeResponse
            {
                Id = acc.Id,
                AccountNumber = acc.AccountNumber,
                ParentAccountId = acc.ParentAccountId,
                ParentAccountName = acc.ParentAccount?.NameAR,
                NameAR = acc.NameAR,
                NameEN = acc.NameEN,
                AccountLevel = acc.AccountLevel,
                AccountType = acc.AccountType.ToString(),
                PreCredit = acc.PreCredit,
                PreDebit = acc.PreDebit,
                AllowPosting = acc.AllowPosting,
                IsParent = acc.IsParent,
                IsActive = acc.IsActive,
                AccountNature = acc.AccountNature,
                CostCenterId = acc.CostCenterId,
                CostCenterName = acc.CostCenterTree?.NameAR,
            };
        }
    }
}
