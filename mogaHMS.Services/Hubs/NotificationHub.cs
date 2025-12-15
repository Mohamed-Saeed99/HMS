//using Microsoft.AspNetCore.SignalR;
//using Microsoft.Extensions.DependencyInjection;
//using mogaHMS.Domain.Interfaces.Notifications;


//namespace mogaHMS.Services.Hubs;


//public class NotificationsHub : Hub<INotificationClient>
//{
//    public async Task JoinUserGroup(string userId)
//    {
//        if (!string.IsNullOrEmpty(userId))
//        {
//            await Groups.AddToGroupAsync(Context.ConnectionId, userId);

//            Console.WriteLine($"User {userId}User {Context.ConnectionId}");

//            await SendCurrentUnreadCount(userId);
//        }
//    }

//    private async Task SendCurrentUnreadCount(string userId)
//    {
//        try
//        {
//            var service = Context.GetHttpContext().RequestServices.GetRequiredService<INotificationService>();
//            var countResult = await service.GetUnreadCountAsync(userId);
//            if (countResult.IsSuccess)
//            {
//                await Clients.Caller.UnreadCountUpdated(countResult.Result);
//                Console.WriteLine($"Sent initial unread count {countResult.Result} to user {userId}");
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error sending initial count to {userId}: {ex.Message}");
//        }
//    }

//    public override async Task OnConnectedAsync()
//    {
//        var httpContext = Context.GetHttpContext();
//        var userId = httpContext?.Request.Query["userId"].ToString();

//        if (!string.IsNullOrEmpty(userId))
//        {
//            Console.WriteLine($"User {userId} connecting...");
//        }

//        await base.OnConnectedAsync();
//    }

//    public override async Task OnDisconnectedAsync(Exception? exception)
//    {
//        var httpContext = Context.GetHttpContext();
//        var userId = httpContext?.Request.Query["userId"].ToString();

//        if (!string.IsNullOrEmpty(userId))
//        {
//            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
//            Console.WriteLine($"User {userId} disconnected - Connection: {Context.ConnectionId}");
//        }

//        await base.OnDisconnectedAsync(exception);
//    }
//}
