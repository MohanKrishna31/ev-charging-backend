using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Timing;
using Volo.Abp.Users;

namespace nApps.Futs.Notifications;

[Authorize]
public class NotificationTestAppService : ApplicationService
{
    private readonly INotificationPublisher _notificationPublisher;

    public NotificationTestAppService(INotificationPublisher notificationManager)
    {
        _notificationPublisher = notificationManager;
    }

    public async Task SendTestAsync()
    {
        await _notificationPublisher.NotifyUserAsync(
            CurrentUser.GetId(),
            new NotificationDto
            {
                Type = NotificationType.Generic,
                Title = "SignalR Test",
                Message = "Hello from EV Charging CMS!",
                Time = Clock.Now
            });
    }
}