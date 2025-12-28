using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace mogaHMS.API.Controllers
{
    [ApiController]
    [Authorize]
    public abstract class SecureApiController : ControllerBase
    {
    }
}
