using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Notifications;

public class NotificationResponse
{
    public int Id { get; set; }
    public string Text { get; set; }
    public string Type { get; set; }
    public DateTime? Time { get; set; }
    public bool IsRead { get; set; }
    public string? Url { get; set; }
    public string? UserId { get; set; }
}
