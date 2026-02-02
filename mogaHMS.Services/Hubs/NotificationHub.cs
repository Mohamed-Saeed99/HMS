using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using mogaHMS.Domain.Interfaces.Notifications;

namespace mogaHMS.Services.Hubs;

public class NotificationsHub : Hub<INotificationClient>
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.GetHttpContext()?.Request.Query["userId"].ToString();

        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
            Console.WriteLine($"User {userId} connected and joined group");

            await SendCurrentUnreadCount(userId);
        }

        await base.OnConnectedAsync();
    }

    private async Task SendCurrentUnreadCount(string userId)
    {
        try
        {
            var service = Context.GetHttpContext()!
                .RequestServices
                .GetRequiredService<INotificationService>();

            var countResult = await service.GetUnreadCountAsync(userId);

            if (countResult.IsSuccess)
            {
                await Clients.Caller.UnreadCountUpdated(countResult.Result);
                Console.WriteLine($"Initial unread count {countResult.Result} sent to {userId}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unread count error: {ex.Message}");
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.GetHttpContext()?.Request.Query["userId"].ToString();

        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
            Console.WriteLine($"User {userId} disconnected");
        }

        await base.OnDisconnectedAsync(exception);
    }
}
