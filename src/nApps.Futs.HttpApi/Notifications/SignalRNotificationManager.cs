using Microsoft.AspNetCore.SignalR;
using nApps.Futs.Hubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nApps.Futs.Notifications;

public class SignalRNotificationManager : INotificationPublisher
{
    private readonly IHubContext<NotificationHub> _hubContext;
    public SignalRNotificationManager(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }
    public Task NotifyUserAsync(Guid userId, NotificationDto notification)
    {
        return _hubContext.Clients.User(userId.ToString()).SendAsync(NotificationEvents.NotificationReceived, notification);
    }

    public Task NotifyUsersAsync(IEnumerable<Guid> userIds,NotificationDto notification)
    {
        return _hubContext.Clients.Users(userIds.Select(x => x.ToString())).SendAsync(NotificationEvents.NotificationReceived,notification);
    }

    public Task NotifyAllAsync(NotificationDto notification)
    {
        return _hubContext.Clients.All.SendAsync(NotificationEvents.NotificationReceived,notification);
    }
}