using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.Staff
{
    public class StaffCountsResponse
    {
        public Dictionary<string, int> JobTitleCounts { get; set; } = new();
    }
}
