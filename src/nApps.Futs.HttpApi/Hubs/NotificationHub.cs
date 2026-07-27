using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using nApps.Futs.Notifications;
using Polly;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Users;

namespace nApps.Futs.Hubs;

[Authorize]
public class NotificationHub : Hub
{
}
