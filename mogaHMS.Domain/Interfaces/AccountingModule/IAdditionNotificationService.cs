using mogaHMS.Domain.Contracts.AccountingModule.AdditionNotice;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.AccountingModule
{
    public interface IAdditionNotificationService
    {
        Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(AdditionNotificationRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<AdditionNotificationResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
        Task<ApiResponse<AdditionNotificationResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, AdditionNotificationRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
