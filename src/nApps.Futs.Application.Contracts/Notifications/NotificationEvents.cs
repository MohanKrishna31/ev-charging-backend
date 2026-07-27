using System;
using System.Collections.Generic;
using System.Text;

namespace nApps.Futs.Notifications;

public static class NotificationEvents
{
    /// <summary>
    /// Client method name that React Native subscribes to.
    /// </summary>
    public const string NotificationReceived = "NotificationReceived";

    public const string ChargingStarted = "ChargingStarted";

    public const string ChargingProgress = "ChargingProgress";

    public const string ChargingStopped = "ChargingStopped";

    public const string ChargingCompleted = "ChargingCompleted";

    public const string WalletUpdated = "WalletUpdated";

    public const string ReservationUpdated = "ReservationUpdated";

    public const string ChargerStatusChanged = "ChargerStatusChanged";

    public const string PaymentCompleted = "PaymentCompleted";
}
