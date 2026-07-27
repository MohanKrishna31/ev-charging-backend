using System;
using System.Collections.Generic;
using System.Text;

namespace nApps.Futs.Notifications;

public enum NotificationType
{
    Generic = 0,

    ChargingStarted = 1,
    ChargingProgress = 2,
    ChargingStopped = 3,
    ChargingCompleted = 4,

    ReservationCreated = 10,
    ReservationCancelled = 11,
    ReservationExpired = 12,

    WalletUpdated = 20,

    PaymentSucceeded = 30,
    PaymentFailed = 31,

    ChargerOnline = 40,
    ChargerOffline = 41,

    FaultRaised = 50,
    FaultCleared = 51
}