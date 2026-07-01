using Microsoft.AspNetCore.SignalR;

namespace EvCharging.Cms.Api.Hubs;

/// <summary>
/// SignalR hub for real-time EV charging events.
///
/// Events the server pushes to clients:
///   "connectorStateChanged"  – ConnectorDocument  (status, power, current, energy, vehicle, charging flag)
///   "chargerOnline"          – { chargePointId, vendor, model, firmware }
///   "chargerOffline"         – { chargePointId }
///   "sessionStarted"         – ChargingSessionDocument
///   "sessionEnded"           – { chargePointId, transactionId, energyKwh, estimatedCost, reason }
///
/// Client can call:
///   hub.invoke("SubscribeCharger", "CP001")   → join group, receive only that charger's events
///   hub.invoke("UnsubscribeCharger", "CP001") → leave group
///   (no args = global group "all", receives everything)
/// </summary>
public sealed class ChargingHub : Hub
{
    // Join a group to receive events for a specific charger only
    public Task SubscribeCharger(string chargePointId)
        => Groups.AddToGroupAsync(Context.ConnectionId, GroupName(chargePointId));

    // Leave a specific charger group
    public Task UnsubscribeCharger(string chargePointId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(chargePointId));

    public static string GroupName(string chargePointId) => $"cp:{chargePointId}";
}
