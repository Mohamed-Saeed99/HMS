using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Radiology
{
    public class UpdateRadiologyOrderStatusRequest
    {
        public RadiologyStatus Status { get; set; }
    }

}
