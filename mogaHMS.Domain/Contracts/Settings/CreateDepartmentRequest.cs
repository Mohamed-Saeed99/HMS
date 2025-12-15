using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class CreateDepartmentRequest
    {
        public string Name { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
