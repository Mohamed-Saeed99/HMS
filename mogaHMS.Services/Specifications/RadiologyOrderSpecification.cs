using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class RadiologyOrderSpecification : BaseSpecification<RadiologyOrder>
    {
        public RadiologyOrderSpecification(int encounterId)
            : base(o => o.EncounterId == encounterId && !o.IsDeleted)
        {
            AddInclude(o => o.Items);
            AddInclude("Items.RadiologyTest");
        }

        public RadiologyOrderSpecification(int id, bool byId)
            : base(o => o.Id == id && !o.IsDeleted)
        {
            AddInclude(o => o.Items);
            AddInclude("Items.RadiologyTest");
        }
    }

}
