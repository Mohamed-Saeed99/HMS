using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums;

public enum AppStatusCode
{
    Success = 200,
    Failed = 400,
    Unauthorized = 401,
    NotFound = 404,
    Conflict = 409
}
