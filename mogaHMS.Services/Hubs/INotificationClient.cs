using mogaHMS.Domain.Contracts.Notifications;

namespace mogaHMS.Services.Hubs
{
    public interface INotificationClient
    {
        Task ReceiveNotification(NotificationResponse notification);
        Task UnreadCountUpdated(int count);
    }
}
