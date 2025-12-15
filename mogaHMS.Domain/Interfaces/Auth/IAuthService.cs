using mogaHMS.Domain.Contracts.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponse>> LoginAsync(LoginUserRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<string>> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken);

    }
}
