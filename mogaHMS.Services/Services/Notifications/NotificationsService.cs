using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.Notifications;
using mogaHMS.Domain.Interfaces.Notifications;
using mogaHMS.Services.Services.Hubs;

namespace mogaHMS.Services.Services.Notifications;


public class NotificationService
    (IUnitOfWork unitOfWork,
     ILogger<NotificationService> logger,
     IHubContext<NotificationsHub, INotificationClient> hubContext) : INotificationService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<NotificationService> _logger = logger;
    private readonly IHubContext<NotificationsHub, INotificationClient> _hubContext = hubContext;

    public async Task<ApiResponse<PagedResponse<NotificationResponse>>> GetUserNotificationsAsync(
        string userId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Repository<Domain.Entities.Notification>()
            .Query(x => x.UserId == userId)
            .OrderByDescending(x => x.Time);

        var total = await query.CountAsync(cancellationToken);
        var notifications = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationResponse
            {
                Id = n.Id,
                Text = n.Text,
                Type = n.Type,
                Time = n.Time,
                IsRead = n.IsRead,
                Url = n.Url,
                UserId = n.UserId
            })
            .ToListAsync(cancellationToken);

        var pagedResponse = new PagedResponse<NotificationResponse>(notifications, total, page, pageSize);

        return ApiResponse<PagedResponse<NotificationResponse>>.Success(AppErrors.Success, pagedResponse);
    }

    public async Task<ApiResponse<NotificationResponse>> CreateNotificationAsync(
        string userId, string text, string type, string url = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var notification = new Notification
            {
                UserId = userId,
                Text = text,
                Type = type,
                Time = DateTime.UtcNow,
                IsRead = false,
                Url = url
            };

            await _unitOfWork.Repository<Notification>().AddAsync(notification, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            var response = new NotificationResponse
            {
                Id = notification.Id,
                Text = notification.Text,
                Type = notification.Type,
                Time = notification.Time,
                IsRead = notification.IsRead,
                Url = notification.Url,
                UserId = notification.UserId
            };

            // Broadcast to user group
            await _hubContext.Clients.Group(userId).ReceiveNotification(response);

            // Update unread count
            var unreadCount = await _unitOfWork.Repository<Notification>()
                .Query(x => x.UserId == userId && !x.IsRead)
                .CountAsync(cancellationToken);

            await _hubContext.Clients.Group(userId).UnreadCountUpdated(unreadCount);

            return ApiResponse<NotificationResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating notification for user {UserId}", userId);
            return ApiResponse<NotificationResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await _unitOfWork.Repository<Domain.Entities.Notification>()
            .Query(x => x.Id == notificationId)
            .FirstOrDefaultAsync(cancellationToken);

        if (notification == null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        notification.IsRead = true;
        _unitOfWork.Repository<Domain.Entities.Notification>().Update(notification);
        await _unitOfWork.CompleteAsync(cancellationToken);

        // Broadcast unread count update
        try
        {
            var unreadCount = await _unitOfWork.Repository<Domain.Entities.Notification>()
                .Query(x => x.UserId == notification.UserId && !x.IsRead)
                .CountAsync(cancellationToken);

            await _hubContext.Clients.Group(notification.UserId).UnreadCountUpdated(unreadCount);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "SignalR unread count push failed for user {UserId}", notification.UserId);
        }

        return ApiResponse<string>.Success(AppErrors.UpdateSuccess, "Notification marked as read");
    }

    public async Task<ApiResponse<string>> MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var notifications = await _unitOfWork.Repository<Notification>()
            .Query(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            _unitOfWork.Repository<Notification>().Update(notification);
            _unitOfWork.Repository<Domain.Entities.Notification>().Update(notification);
        }

        await _unitOfWork.CompleteAsync(cancellationToken);

        try
        {
            await _hubContext.Clients.User(userId).UnreadCountUpdated(0);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "SignalR unread count push failed for user {UserId}", userId);
        }

        return ApiResponse<string>.Success(AppErrors.Success, "All notifications marked as read");
    }

    public async Task<ApiResponse<int>> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var count = await _unitOfWork.Repository<Domain.Entities.Notification>()
            .Query(x => x.UserId == userId && !x.IsRead)
            .CountAsync(cancellationToken);

        return ApiResponse<int>.Success(AppErrors.Success, count);
    }
}
