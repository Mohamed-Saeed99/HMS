using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class BedResponse
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public BedStatus Status { get; set; }
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }

    }

}
