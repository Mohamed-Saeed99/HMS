using mogaHMS.Domain.Contracts.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Notifications;

public interface INotificationService
{
    Task<ApiResponse<PagedResponse<NotificationResponse>>> GetUserNotificationsAsync(string userId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ApiResponse<NotificationResponse>> CreateNotificationAsync(string userId, string text, string type, string url = null, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default);
}
