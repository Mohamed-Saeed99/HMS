using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Settings
{
    public class RoomResponse
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public RoomType Type { get; set; }
        public RoomStatus Status { get; set; }
        public decimal DailyPrice { get; set; }
        public int WardId { get; set; }
        public string WardName { get; set; }
        public IReadOnlyList<BedResponse>? Beds { get; set; }
    }
}
