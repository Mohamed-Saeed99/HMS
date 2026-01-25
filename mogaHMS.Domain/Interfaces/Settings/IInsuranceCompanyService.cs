using mogaHMS.Domain.Contracts.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Settings
{
    public interface IInsuranceCompanyService
    {
        Task<ApiResponse<string>> CreateInsuranceCompanyAsync(InsuranceCompanyCreateRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<IReadOnlyList<InsuranceCompanyResponse>>> GetAllInsuranceCompaniesAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<InsuranceCompanyDetailsResponse>> GetInsuranceCompanyByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateInsuranceCompanyAsync(int id, InsuranceCompanyCreateRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> InactiveInsuranceCompanyAsync(int id, CancellationToken cancellationToken = default);
    }
}
