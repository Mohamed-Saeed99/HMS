using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.JobLevel
{
    public class JobLevelResponse : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }


    }

}
