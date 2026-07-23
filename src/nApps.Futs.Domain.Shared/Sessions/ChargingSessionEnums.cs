namespace nApps.Futs.Sessions;

public enum ChargingPaymentStatus
{
    Unknown = 0,
    Pending = 1,
    Authorized = 2,
    Paid = 3,
    Refunded = 4,
    Failed = 5
}

public enum ChargingSessionStatus
{
    Upcoming = 0,
    Preparing = 1,
    Charging = 2,
    Suspended = 3,
    Completed = 4,
    Stopped = 5,
    Cancelled = 6,
    Faulted = 7
}
