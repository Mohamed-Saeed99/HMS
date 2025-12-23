using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.JobTitle
{
    public class JobTitleResponse : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }
        public int? JobDepartmentId { get; set; }
        public string? JobDepartmentName { get; set; }
    }
}
