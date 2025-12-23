using mogaHMS.Domain.Contracts.HR.JobLevel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.HR_Module
{
    public interface IJobLevelService
    {
        Task<ApiResponse<string>> CreateAsync(JobLevelRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, JobLevelRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<JobLevelResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<IReadOnlyList<JobLevelResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }

}
