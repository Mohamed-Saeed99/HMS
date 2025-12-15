using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class LabOrderSpecification : BaseSpecification<LabOrder>
    {
        public LabOrderSpecification(int id)
            : base(x => x.Id == id && !x.IsDeleted)
        {
            AddIncludes();
        }

        public LabOrderSpecification(int encounterId, bool byEncounter)
            : base(x => x.EncounterId == encounterId && !x.IsDeleted)
        {
            AddIncludes();
            ApplyOrderByDescending(x => x.CreatedOn);
        }

        private void AddIncludes()
        {
            AddInclude(x => x.Encounter);
            AddInclude("Items.LabTest");
        }
    }
}
