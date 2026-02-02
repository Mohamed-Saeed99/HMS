using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Appointments
{
    public class AppointmentSummaryResponse
    {
        public int TotalGeneral { get; set; }
        public int TotalConsultation { get; set; }
        public int TotalFollowUp { get; set; }

        public int Pending { get; set; }
        public int CheckedIn { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
    }
}
