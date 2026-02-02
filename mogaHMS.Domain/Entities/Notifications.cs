using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class Notification
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Type { get; set; }
    public DateTime? Time { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
    public string? Url { get; set; }
    public string? UserId { get; set; }
}