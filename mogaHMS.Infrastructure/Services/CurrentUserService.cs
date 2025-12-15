using mogaHMS.Domain.Interfaces.Common;
using Microsoft.AspNetCore.Http;
using mogaHMS.Domain.Extensions;

namespace mogaHMS.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public string? UserId =>
        _httpContextAccessor.HttpContext?.User?.GetUserId();
}
