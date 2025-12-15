using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Wrappers;

public record ErrorModel(string Message, AppStatusCode Status)
{
    public static readonly ErrorModel None = new(string.Empty, AppStatusCode.Success);
}
