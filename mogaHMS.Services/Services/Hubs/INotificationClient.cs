using mogaHMS.Domain.Contracts.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.Hubs
{
    public interface INotificationClient
    {
        Task ReceiveNotification(NotificationResponse notification);
        Task UnreadCountUpdated(int count);
    }}
