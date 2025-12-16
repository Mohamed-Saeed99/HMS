using mogaHMS.Domain.Contracts.AccountingModule.Bank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingModule
{
    public interface IBankService
    {
        Task<ApiResponse<string>> CreateAsync(BankRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, BankRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<BankResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<BankResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
