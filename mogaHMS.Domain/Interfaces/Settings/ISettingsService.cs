using mogaHMS.Domain.Contracts.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Settings
{
    public interface ISettingsService
    {
        Task<ApiResponse<SystemConfigurationDTO>> GetAsync(
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> SaveAsync(
            SystemConfigurationDTO request,
            CancellationToken cancellationToken = default);
    }

}
