using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace nApps.Futs.Notifications;

public interface INotificationPublisher
{
    Task NotifyUserAsync(Guid userId,NotificationDto notification);

    Task NotifyUsersAsync(IEnumerable<Guid> userIds,NotificationDto notification);

    Task NotifyAllAsync(NotificationDto notification);
}