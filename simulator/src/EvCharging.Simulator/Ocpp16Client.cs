using System.Text.Json;
using EvCharging.Core.Ocpp;

namespace EvCharging.Simulator;

/// <summary>
/// OCPP 1.6 charge-point simulator client.
/// Exposes every CP→CSMS message as a strongly-typed async method.
/// </summary>
public sealed class Ocpp16Client : OcppClientBase
{
    // ─── Connection ───────────────────────────────────────────

    public Task ConnectAsync(string serverUrl, string chargePointId, string secret)
        => ConnectCoreAsync(serverUrl, chargePointId, secret, OcppConstants.Protocol16);

    // ─── Boot / Identity ──────────────────────────────────────

    /// <summary>Send BootNotification. Required after connect.</summary>
    public Task<Ocpp16.BootNotificationResponse?> BootNotificationAsync(
        string vendor, string model,
        string? serial = null, string? firmware = null,
        string? meterType = null, string? meterSerial = null)
        => CallAsync<Ocpp16.BootNotificationResponse>("BootNotification",
            new Ocpp16.BootNotificationRequest(vendor, model, serial, null, firmware, null, null, meterType, meterSerial));

    // ─── Heartbeat ────────────────────────────────────────────

    /// <summary>Periodic keep-alive. Server responds with current time.</summary>
    public Task<Ocpp16.HeartbeatResponse?> HeartbeatAsync()
        => CallAsync<Ocpp16.HeartbeatResponse>("Heartbeat", new Ocpp16.HeartbeatRequest());

    // ─── Authorization ────────────────────────────────────────

    /// <summary>Authorize an RFID / ID tag before starting a session.</summary>
    public Task<Ocpp16.AuthorizeResponse?> AuthorizeAsync(string idTag)
        => CallAsync<Ocpp16.AuthorizeResponse>("Authorize", new Ocpp16.AuthorizeRequest(idTag));

    // ─── Transactions ─────────────────────────────────────────

    /// <summary>Start a charging transaction.</summary>
    public Task<Ocpp16.StartTransactionResponse?> StartTransactionAsync(
        int connectorId, string idTag, int meterStartWh, int? reservationId = null)
        => CallAsync<Ocpp16.StartTransactionResponse>("StartTransaction",
            new Ocpp16.StartTransactionRequest(connectorId, idTag, meterStartWh, DateTime.UtcNow, reservationId));

    /// <summary>Stop a charging transaction.</summary>
    public Task<Ocpp16.StopTransactionResponse?> StopTransactionAsync(
        int transactionId, int meterStopWh,
        string reason = Ocpp16.StopReason.Local, string? idTag = null,
        IReadOnlyList<Ocpp16.MeterValue>? transactionData = null)
        => CallAsync<Ocpp16.StopTransactionResponse>("StopTransaction",
            new Ocpp16.StopTransactionRequest(transactionId, meterStopWh, DateTime.UtcNow, reason, idTag, transactionData));

    // ─── Status ───────────────────────────────────────────────

    /// <summary>Report connector status change (Available, Charging, Preparing, …).</summary>
    public Task<Ocpp16.StatusNotificationResponse?> StatusNotificationAsync(
        int connectorId, string status,
        string errorCode = Ocpp16.ErrorCode.NoError,
        string? info = null, string? vendorId = null, string? vendorErrorCode = null)
        => CallAsync<Ocpp16.StatusNotificationResponse>("StatusNotification",
            new Ocpp16.StatusNotificationRequest(connectorId, errorCode, status, info, DateTime.UtcNow, vendorId, vendorErrorCode));

    // ─── Meter Values ─────────────────────────────────────────

    /// <summary>Send one or more meter value samples.</summary>
    public Task<Ocpp16.MeterValuesResponse?> MeterValuesAsync(
        int connectorId, int? transactionId, params Ocpp16.MeterValue[] values)
        => CallAsync<Ocpp16.MeterValuesResponse>("MeterValues",
            new Ocpp16.MeterValuesRequest(connectorId, transactionId, values));

    /// <summary>Convenience: send common AC power + current + energy sample.</summary>
    public Task<Ocpp16.MeterValuesResponse?> MeterValuesAcAsync(
        int connectorId, int? transactionId,
        double powerW, double currentA, double energyWh)
    {
        var mv = new Ocpp16.MeterValue(DateTime.UtcNow, new[]
        {
            new Ocpp16.SampledValue(((int)powerW).ToString(),   Measurand: "Power.Active.Import",          Unit: "W"),
            new Ocpp16.SampledValue(((int)currentA).ToString(), Measurand: "Current.Import",               Unit: "A"),
            new Ocpp16.SampledValue(((int)energyWh).ToString(), Measurand: "Energy.Active.Import.Register", Unit: "Wh"),
        });
        return MeterValuesAsync(connectorId, transactionId, mv);
    }

    /// <summary>Convenience: send common DC power + voltage + current + energy sample.</summary>
    public Task<Ocpp16.MeterValuesResponse?> MeterValuesDcAsync(
        int connectorId, int? transactionId,
        double powerW, double voltageV, double currentA, double energyWh)
    {
        var mv = new Ocpp16.MeterValue(DateTime.UtcNow, new[]
        {
            new Ocpp16.SampledValue(((int)powerW).ToString(),   Measurand: "Power.Active.Import",          Unit: "W"),
            new Ocpp16.SampledValue(((int)voltageV).ToString(), Measurand: "Voltage",                      Unit: "V"),
            new Ocpp16.SampledValue(((int)currentA).ToString(), Measurand: "Current.Import",               Unit: "A"),
            new Ocpp16.SampledValue(((int)energyWh).ToString(), Measurand: "Energy.Active.Import.Register", Unit: "Wh"),
        });
        return MeterValuesAsync(connectorId, transactionId, mv);
    }

    // ─── Data Transfer ────────────────────────────────────────

    /// <summary>Send vendor-specific data to the CSMS.</summary>
    public Task<Ocpp16.DataTransferResponse?> DataTransferAsync(
        string vendorId, string? messageId = null, string? data = null)
        => CallAsync<Ocpp16.DataTransferResponse>("DataTransfer",
            new Ocpp16.DataTransferRequest(vendorId, messageId, data));

    // ─── Diagnostics ──────────────────────────────────────────

    /// <summary>Notify CSMS of diagnostics upload progress.</summary>
    public Task<Ocpp16.DiagnosticsStatusNotificationResponse?> DiagnosticsStatusNotificationAsync(string status)
        => CallAsync<Ocpp16.DiagnosticsStatusNotificationResponse>("DiagnosticsStatusNotification",
            new Ocpp16.DiagnosticsStatusNotificationRequest(status));

    // ─── Firmware ─────────────────────────────────────────────

    /// <summary>Notify CSMS of firmware update progress.</summary>
    public Task<Ocpp16.FirmwareStatusNotificationResponse?> FirmwareStatusNotificationAsync(string status)
        => CallAsync<Ocpp16.FirmwareStatusNotificationResponse>("FirmwareStatusNotification",
            new Ocpp16.FirmwareStatusNotificationRequest(status));

    // ─── Server-command handler ───────────────────────────────

    /// <summary>
    /// Auto-respond to common server-initiated commands (ChangeAvailability,
    /// RemoteStart/Stop, Reset, GetConfiguration, ClearCache, etc.).
    /// Wire up in Program.cs:  client.OnServerCommand += client.HandleServerCommandAsync;
    /// </summary>
    public async Task HandleServerCommandAsync(string action, JsonElement payload, string msgId)
    {
        Log($"Handling server command: {action}", ConsoleColor.DarkYellow);

        object response = action switch
        {
            "ChangeAvailability"    => new { Status = "Accepted" },
            "ChangeConfiguration"   => new { Status = "Accepted" },
            "ClearCache"            => new { Status = "Accepted" },
            "GetConfiguration"      => new { ConfigurationKey = Array.Empty<object>(), UnknownKey = Array.Empty<string>() },
            "RemoteStartTransaction" => new { Status = "Accepted" },
            "RemoteStopTransaction"  => new { Status = "Accepted" },
            "Reset"                 => new { Status = "Accepted" },
            "UnlockConnector"       => new { Status = "Unlocked" },
            "GetDiagnostics"        => new { FileName = "diagnostics.log" },
            "UpdateFirmware"        => new { },
            "ReserveNow"            => new { Status = "Accepted" },
            "CancelReservation"     => new { Status = "Accepted" },
            "TriggerMessage"        => new { Status = "Accepted" },
            "GetLocalListVersion"   => new { ListVersion = 1 },
            "SendLocalList"         => new { Status = "Accepted" },
            "SetChargingProfile"    => new { Status = "Accepted" },
            "ClearChargingProfile"  => new { Status = "Accepted" },
            "GetCompositeSchedule"  => new { Status = "Accepted" },
            "DataTransfer"          => new { Status = "Accepted" },
            _ => new { Status = "NotImplemented" }
        };

        await RespondAsync(msgId, response);
    }

    // ─── Full Scenario Helpers ────────────────────────────────

    /// <summary>Run a complete AC charging session (BootNotification → StopTransaction).</summary>
    public async Task<int> RunAcChargingSessionAsync(
        string vendor, string model, string idTag,
        int connectorId, int meterStartWh, double powerW, double currentA,
        int sampleIntervalMs = 2000, int sampleCount = 5)
    {
        await BootNotificationAsync(vendor, model);
        await Task.Delay(300);
        await StatusNotificationAsync(connectorId, Ocpp16.ConnectorStatus.Preparing);
        await Task.Delay(300);
        var authResp = await AuthorizeAsync(idTag);
        if (authResp?.IdTagInfo.Status != "Accepted")
        {
            await StatusNotificationAsync(connectorId, Ocpp16.ConnectorStatus.Available);
            Log("Authorization rejected.", ConsoleColor.Red);
            return -1;
        }

        var startResp = await StartTransactionAsync(connectorId, idTag, meterStartWh);
        var txId = startResp?.TransactionId ?? 1;
        await Task.Delay(300);
        await StatusNotificationAsync(connectorId, Ocpp16.ConnectorStatus.Charging);

        double energy = meterStartWh;
        for (var i = 0; i < sampleCount; i++)
        {
            await Task.Delay(sampleIntervalMs);
            energy += powerW * (sampleIntervalMs / 3600000.0);
            await MeterValuesAcAsync(connectorId, txId, powerW, currentA, energy);
        }

        await StopTransactionAsync(txId, (int)energy);
        await Task.Delay(300);
        await StatusNotificationAsync(connectorId, Ocpp16.ConnectorStatus.Available);
        return txId;
    }

    /// <summary>Run a complete DC fast-charging session.</summary>
    public async Task<int> RunDcChargingSessionAsync(
        string vendor, string model, string idTag,
        int connectorId, int meterStartWh, double powerW, double voltageV, double currentA,
        int sampleIntervalMs = 2000, int sampleCount = 5)
    {
        await BootNotificationAsync(vendor, model);
        await Task.Delay(300);
        await StatusNotificationAsync(connectorId, Ocpp16.ConnectorStatus.Preparing);
        await Task.Delay(300);

        var startResp = await StartTransactionAsync(connectorId, idTag, meterStartWh);
        var txId = startResp?.TransactionId ?? 1;
        await Task.Delay(300);
        await StatusNotificationAsync(connectorId, Ocpp16.ConnectorStatus.Charging);

        double energy = meterStartWh;
        for (var i = 0; i < sampleCount; i++)
        {
            await Task.Delay(sampleIntervalMs);
            energy += powerW * (sampleIntervalMs / 3600000.0);
            await MeterValuesDcAsync(connectorId, txId, powerW, voltageV, currentA, energy);
        }

        await StopTransactionAsync(txId, (int)energy, Ocpp16.StopReason.EVDisconnected);
        await Task.Delay(300);
        await StatusNotificationAsync(connectorId, Ocpp16.ConnectorStatus.Available);
        return txId;
    }
}
