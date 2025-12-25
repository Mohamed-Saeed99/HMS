using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class GetStoresMovementsRequest
    {
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }

        public int? MainGroupId { get; set; }
        public int? ItemGroupId { get; set; }
    }

}
