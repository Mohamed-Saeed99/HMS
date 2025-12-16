using mogaHMS.Domain.Contracts.AccountingModule.AccountTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingGuidance
{
    public interface IAccountTreeService
    {
        Task<ApiResponse<List<AccountTreeResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<AccountTreeResponse>> GetByIdAsync(int accountId, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<AccountTreeResponse>>> GetHierarchicalAsync(string? searchText = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<AccountTreeResponse>> CreateAsync(AccountTreeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<AccountTreeResponse>> UpdateAsync(int accountId, AccountTreeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<bool>> DeleteAsync(int accountId, CancellationToken cancellationToken = default);
        // Helpers
        Task<ApiResponse<string>> GenerateAccountNumberAsync(int? parentAccountId, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> ImportAccountTreeFromExcel(Stream excelFile, CancellationToken cancellationToken);

        //Task<ApiResponse<List<AccountTypeResponse>>> GetAccountTypesAsync(CancellationToken cancellationToken = default);

        // no need for GetCurrencySelector and GetAccountsSelector
    }
}
