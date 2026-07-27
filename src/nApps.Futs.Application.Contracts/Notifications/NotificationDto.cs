using System;
using System.Collections.Generic;
using System.Text;

namespace nApps.Futs.Notifications;

public class NotificationDto
{
    public NotificationType Type { get; set; }

    public string Title { get; set; } = default!;

    public string Message { get; set; } = default!;

    /// <summary>
    /// Optional JSON payload.
    /// </summary>
    public object? Data { get; set; }

    public DateTime Time { get; set; } = DateTime.UtcNow;
}
