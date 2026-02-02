using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Enums.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.JobDepartment
{
    public class JobDepartmentResponse : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }
        public SystemDepartment SystemDepartment { get; set; }

    }

}
