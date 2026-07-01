using System.Text.Json;
using EvCharging.Core.Ocpp;

namespace EvCharging.Simulator;

/// <summary>
/// OCPP 2.0.1 charge-point simulator client.
/// Exposes every CP→CSMS message as a strongly-typed async method.
/// </summary>
public sealed class Ocpp201Client : OcppClientBase
{
    // ─── Connection ───────────────────────────────────────────

    public Task ConnectAsync(string serverUrl, string chargePointId, string secret)
        => ConnectCoreAsync(serverUrl, chargePointId, secret, OcppConstants.Protocol201);

    // ─── Boot / Identity ──────────────────────────────────────

    /// <summary>Send BootNotification. Required after connect.</summary>
    public Task<Ocpp201.BootNotificationResponse?> BootNotificationAsync(
        string vendor, string model,
        string? serial = null, string? firmware = null,
        string reason = "PowerUp")
        => CallAsync<Ocpp201.BootNotificationResponse>("BootNotification",
            new Ocpp201.BootNotificationRequest(reason,
                new Ocpp201.ChargingStationType(model, vendor, serial, firmware)));

    // ─── Heartbeat ────────────────────────────────────────────

    /// <summary>Periodic keep-alive.</summary>
    public Task<Ocpp201.HeartbeatResponse?> HeartbeatAsync()
        => CallAsync<Ocpp201.HeartbeatResponse>("Heartbeat", new Ocpp201.HeartbeatRequest());

    // ─── Authorization ────────────────────────────────────────

    /// <summary>Authorize an ID token before starting a session.</summary>
    public Task<Ocpp201.AuthorizeResponse?> AuthorizeAsync(string idToken, string tokenType = "ISO14443")
        => CallAsync<Ocpp201.AuthorizeResponse>("Authorize",
            new Ocpp201.AuthorizeRequest(new Ocpp201.IdTokenType(idToken, tokenType)));

    // ─── Status Notification ──────────────────────────────────

    /// <summary>Report EVSE/connector status change.</summary>
    public Task<Ocpp201.StatusNotificationResponse?> StatusNotificationAsync(
        int evseId, int connectorId, string connectorStatus)
        => CallAsync<Ocpp201.StatusNotificationResponse>("StatusNotification",
            new Ocpp201.StatusNotificationRequest(DateTime.UtcNow, connectorStatus, evseId, connectorId));

    // ─── Transaction Events ───────────────────────────────────

    /// <summary>Signal that a transaction has started.</summary>
    public Task<Ocpp201.TransactionEventResponse?> TransactionStartedAsync(
        string transactionId, int evseId, string idToken,
        string tokenType = "ISO14443", int seqNo = 1)
        => CallAsync<Ocpp201.TransactionEventResponse>("TransactionEvent",
            new Ocpp201.TransactionEventRequest(
                "Started", DateTime.UtcNow,
                Ocpp201.TriggerReason.Authorized, seqNo,
                new Ocpp201.TransactionType(transactionId, Ocpp201.ChargingState.EVConnected),
                IdToken: new Ocpp201.IdTokenType(idToken, tokenType),
                Evse: new Ocpp201.EvseType(evseId, 1)));

    /// <summary>Send an intermediate charging update (e.g. meter values during charging).</summary>
    public Task<Ocpp201.TransactionEventResponse?> TransactionUpdatedAsync(
        string transactionId, int evseId, int seqNo,
        string triggerReason = Ocpp201.TriggerReason.MeterValuePeriodic,
        IReadOnlyList<Ocpp201.MeterValue>? meterValues = null)
        => CallAsync<Ocpp201.TransactionEventResponse>("TransactionEvent",
            new Ocpp201.TransactionEventRequest(
                "Updated", DateTime.UtcNow,
                triggerReason, seqNo,
                new Ocpp201.TransactionType(transactionId, Ocpp201.ChargingState.Charging),
                Evse: new Ocpp201.EvseType(evseId, 1),
                MeterValue: meterValues as IReadOnlyList<Ocpp201.MeterValue>));

    /// <summary>Signal that a transaction has ended.</summary>
    public Task<Ocpp201.TransactionEventResponse?> TransactionEndedAsync(
        string transactionId, int evseId, int seqNo,
        string stoppedReason = Ocpp201.TriggerReason.EVDeparted,
        IReadOnlyList<Ocpp201.MeterValue>? meterValues = null)
        => CallAsync<Ocpp201.TransactionEventResponse>("TransactionEvent",
            new Ocpp201.TransactionEventRequest(
                "Ended", DateTime.UtcNow,
                stoppedReason, seqNo,
                new Ocpp201.TransactionType(transactionId, Ocpp201.ChargingState.Idle),
                Evse: new Ocpp201.EvseType(evseId, 1),
                MeterValue: meterValues as IReadOnlyList<Ocpp201.MeterValue>));

    // ─── Meter Values ─────────────────────────────────────────

    /// <summary>Send standalone meter value samples.</summary>
    public Task<Ocpp201.MeterValuesResponse?> MeterValuesAsync(
        int evseId, int? transactionId, params Ocpp201.MeterValue[] values)
        => CallAsync<Ocpp201.MeterValuesResponse>("MeterValues",
            new Ocpp201.MeterValuesRequest(evseId, values, transactionId));

    /// <summary>Convenience: send common AC power + current + energy sample.</summary>
    public Task<Ocpp201.MeterValuesResponse?> MeterValuesAcAsync(
        int evseId, int? transactionId,
        decimal powerKw, decimal currentA, decimal energyKwh)
    {
        var mv = new Ocpp201.MeterValue(DateTime.UtcNow, new[]
        {
            new Ocpp201.SampledValue(powerKw,   Measurand: "Power.Active.Import",           UnitOfMeasure: "kW"),
            new Ocpp201.SampledValue(currentA,  Measurand: "Current.Import",                UnitOfMeasure: "A"),
            new Ocpp201.SampledValue(energyKwh, Measurand: "Energy.Active.Import.Register", UnitOfMeasure: "kWh"),
        });
        return MeterValuesAsync(evseId, transactionId, mv);
    }

    /// <summary>Convenience: send common DC power + voltage + current + energy sample.</summary>
    public Task<Ocpp201.MeterValuesResponse?> MeterValuesDcAsync(
        int evseId, int? transactionId,
        decimal powerKw, decimal voltageV, decimal currentA, decimal energyKwh)
    {
        var mv = new Ocpp201.MeterValue(DateTime.UtcNow, new[]
        {
            new Ocpp201.SampledValue(powerKw,   Measurand: "Power.Active.Import",           UnitOfMeasure: "kW"),
            new Ocpp201.SampledValue(voltageV,  Measurand: "Voltage",                       UnitOfMeasure: "V"),
            new Ocpp201.SampledValue(currentA,  Measurand: "Current.Import",                UnitOfMeasure: "A"),
            new Ocpp201.SampledValue(energyKwh, Measurand: "Energy.Active.Import.Register", UnitOfMeasure: "kWh"),
        });
        return MeterValuesAsync(evseId, transactionId, mv);
    }

    // ─── Data Transfer ────────────────────────────────────────

    public Task<Ocpp201.DataTransferResponse?> DataTransferAsync(
        string vendorId, string? messageId = null, string? data = null)
        => CallAsync<Ocpp201.DataTransferResponse>("DataTransfer",
            new Ocpp201.DataTransferRequest(vendorId, messageId, data));

    // ─── Security ─────────────────────────────────────────────

    public Task<Ocpp201.SecurityEventNotificationResponse?> SecurityEventNotificationAsync(
        string type, string? techInfo = null)
        => CallAsync<Ocpp201.SecurityEventNotificationResponse>("SecurityEventNotification",
            new Ocpp201.SecurityEventNotificationRequest(type, DateTime.UtcNow, techInfo));

    public Task<Ocpp201.SignCertificateResponse?> SignCertificateAsync(
        string csr, string? certType = null)
        => CallAsync<Ocpp201.SignCertificateResponse>("SignCertificate",
            new Ocpp201.SignCertificateRequest(csr, certType));

    // ─── Firmware / Logs ──────────────────────────────────────

    public Task<Ocpp201.FirmwareStatusNotificationResponse?> FirmwareStatusNotificationAsync(
        string status, int? requestId = null)
        => CallAsync<Ocpp201.FirmwareStatusNotificationResponse>("FirmwareStatusNotification",
            new Ocpp201.FirmwareStatusNotificationRequest(status, requestId));

    public Task<Ocpp201.LogStatusNotificationResponse?> LogStatusNotificationAsync(
        string status, int? requestId = null)
        => CallAsync<Ocpp201.LogStatusNotificationResponse>("LogStatusNotification",
            new Ocpp201.LogStatusNotificationRequest(status, requestId));

    // ─── Reports & Monitoring ─────────────────────────────────

    public Task<Ocpp201.NotifyReportResponse?> NotifyReportAsync(
        int requestId, int seqNo,
        IReadOnlyList<Ocpp201.ReportDataType>? reportData = null, bool tbc = false)
        => CallAsync<Ocpp201.NotifyReportResponse>("NotifyReport",
            new Ocpp201.NotifyReportRequest(requestId, DateTime.UtcNow, seqNo, tbc, reportData));

    public Task<Ocpp201.NotifyEventResponse?> NotifyEventAsync(
        int seqNo, IReadOnlyList<Ocpp201.EventDataType> eventData, bool tbc = false)
        => CallAsync<Ocpp201.NotifyEventResponse>("NotifyEvent",
            new Ocpp201.NotifyEventRequest(DateTime.UtcNow, seqNo, eventData, tbc));

    // ─── EV Charging Needs ────────────────────────────────────

    public Task<Ocpp201.NotifyEVChargingNeedsResponse?> NotifyEVChargingNeedsAcAsync(
        int evseId, int energyAmountWh, int minCurrentA, int maxCurrentA, int maxVoltageV,
        DateTime? departureTime = null)
    {
        var needs = new Ocpp201.ChargingNeedsType(
            "AC_single_phase",
            departureTime,
            new Ocpp201.ACChargingParametersType(energyAmountWh, minCurrentA, maxCurrentA, maxVoltageV));
        return CallAsync<Ocpp201.NotifyEVChargingNeedsResponse>("NotifyEVChargingNeeds",
            new Ocpp201.NotifyEVChargingNeedsRequest(evseId, needs));
    }

    public Task<Ocpp201.NotifyEVChargingNeedsResponse?> NotifyEVChargingNeedsDcAsync(
        int evseId, int maxCurrentA, int maxVoltageV, int? energyAmountWh = null,
        int? fullSoC = null, int? bulkSoC = null, DateTime? departureTime = null)
    {
        var needs = new Ocpp201.ChargingNeedsType(
            "DC",
            departureTime,
            DcChargingParameters: new Ocpp201.DCChargingParametersType(maxCurrentA, maxVoltageV, energyAmountWh, FullSoC: fullSoC, BulkSoC: bulkSoC));
        return CallAsync<Ocpp201.NotifyEVChargingNeedsResponse>("NotifyEVChargingNeeds",
            new Ocpp201.NotifyEVChargingNeedsRequest(evseId, needs));
    }

    // ─── Display Messages / Customer Info ────────────────────

    public Task<Ocpp201.NotifyDisplayMessagesResponse?> NotifyDisplayMessagesAsync(
        int requestId, IReadOnlyList<Ocpp201.MessageInfoType>? messages = null, bool tbc = false)
        => CallAsync<Ocpp201.NotifyDisplayMessagesResponse>("NotifyDisplayMessages",
            new Ocpp201.NotifyDisplayMessagesRequest(requestId, tbc, 0, messages));

    public Task<Ocpp201.NotifyCustomerInformationResponse?> NotifyCustomerInformationAsync(
        int requestId, int seqNo, string data, bool tbc = false)
        => CallAsync<Ocpp201.NotifyCustomerInformationResponse>("NotifyCustomerInformation",
            new Ocpp201.NotifyCustomerInformationRequest(data, tbc, seqNo, requestId, DateTime.UtcNow));

    // ─── Server-command handler ───────────────────────────────

    /// <summary>
    /// Auto-respond to common CSMS→CP commands.
    /// Wire up: client.OnServerCommand += client.HandleServerCommandAsync;
    /// </summary>
    public async Task HandleServerCommandAsync(string action, JsonElement payload, string msgId)
    {
        Log($"Handling server command: {action}", ConsoleColor.DarkYellow);

        object response = action switch
        {
            "SetVariables"              => new { SetVariableResult = Array.Empty<object>() },
            "GetVariables"              => new { GetVariableResult = Array.Empty<object>() },
            "GetBaseReport"             => new { Status = "Accepted" },
            "RequestStartTransaction"   => new { Status = "Accepted" },
            "RequestStopTransaction"    => new { Status = "Accepted" },
            "Reset"                     => new { Status = "Accepted" },
            "UnlockConnector"           => new { Status = "Unlocked" },
            "ChangeAvailability"        => new { Status = "Accepted" },
            "ReserveNow"                => new { Status = "Accepted" },
            "CancelReservation"         => new { Status = "Accepted" },
            "TriggerMessage"            => new { Status = "Accepted" },
            "SetChargingProfile"        => new { Status = "Accepted" },
            "ClearChargingProfile"      => new { Status = "Accepted" },
            "GetChargingProfiles"       => new { Status = "Accepted" },
            "GetCompositeSchedule"      => new { Status = "Accepted" },
            "UpdateFirmware"            => new { Status = "Accepted" },
            "GetLog"                    => new { Status = "Accepted" },
            "SetMonitoringBase"         => new { Status = "Accepted" },
            "SetMonitoringLevel"        => new { Status = "Accepted" },
            "SetVariableMonitoring"     => new { SetMonitoringResult = Array.Empty<object>() },
            "ClearVariableMonitoring"   => new { ClearMonitoringResult = Array.Empty<object>() },
            "SetNetworkProfile"         => new { Status = "Accepted" },
            "SendLocalList"             => new { Status = "Accepted" },
            "GetLocalListVersion"       => new { VersionNumber = 1 },
            "ClearCache"                => new { Status = "Accepted" },
            "CustomerInformation"       => new { Status = "Accepted" },
            "GetDisplayMessages"        => new { Status = "Accepted" },
            "ClearDisplayMessage"       => new { Status = "Accepted" },
            "DataTransfer"              => new { Status = "Accepted" },
            "SignCertificate"           => new { Status = "Accepted" },
            "Get15118EVCertificate"     => new { Status = "Accepted", Exiresponse = "" },
            "GetCertificateStatus"      => new { Status = "Accepted" },
            "DeleteCertificate"         => new { Status = "Accepted" },
            "InstallCertificate"        => new { Status = "Accepted" },
            "GetInstalledCertificateIds" => new { Status = "Accepted" },
            _                           => new { Status = "NotImplemented" }
        };

        await RespondAsync(msgId, response);
    }

    // ─── Full Scenario Helpers ────────────────────────────────

    /// <summary>Run a complete AC charging session (BootNotification → TransactionEvent Ended).</summary>
    public async Task RunAcChargingSessionAsync(
        string vendor, string model, string idToken,
        int evseId = 1, decimal startEnergyKwh = 0,
        decimal powerKw = 11, decimal currentA = 16,
        int sampleIntervalMs = 2000, int sampleCount = 5)
    {
        await BootNotificationAsync(vendor, model);
        await Task.Delay(300);
        await StatusNotificationAsync(evseId, 1, Ocpp201.ConnectorStatus.Available);
        await Task.Delay(300);

        var authResp = await AuthorizeAsync(idToken);
        if (authResp?.IdTokenInfo.Status != "Accepted")
        {
            Log("Authorization rejected.", ConsoleColor.Red);
            return;
        }

        var tx = Guid.NewGuid().ToString("N");
        await TransactionStartedAsync(tx, evseId, idToken);
        await Task.Delay(300);
        await StatusNotificationAsync(evseId, 1, Ocpp201.ConnectorStatus.Occupied);

        decimal energy = startEnergyKwh;
        for (var i = 1; i <= sampleCount; i++)
        {
            await Task.Delay(sampleIntervalMs);
            energy += powerKw * (sampleIntervalMs / 3_600_000m);
            var mv = new Ocpp201.MeterValue(DateTime.UtcNow, new[]
            {
                new Ocpp201.SampledValue(powerKw,  Measurand: "Power.Active.Import",           UnitOfMeasure: "kW"),
                new Ocpp201.SampledValue(currentA, Measurand: "Current.Import",                UnitOfMeasure: "A"),
                new Ocpp201.SampledValue(energy,   Measurand: "Energy.Active.Import.Register", UnitOfMeasure: "kWh"),
            });
            await TransactionUpdatedAsync(tx, evseId, i + 1, meterValues: new[] { mv });
        }

        await TransactionEndedAsync(tx, evseId, sampleCount + 2);
        await Task.Delay(300);
        await StatusNotificationAsync(evseId, 1, Ocpp201.ConnectorStatus.Available);
    }

    /// <summary>Run a complete DC fast-charging session.</summary>
    public async Task RunDcChargingSessionAsync(
        string vendor, string model, string idToken,
        int evseId = 1, decimal startEnergyKwh = 0,
        decimal powerKw = 50, decimal voltageV = 400, decimal currentA = 125,
        int sampleIntervalMs = 2000, int sampleCount = 5)
    {
        await BootNotificationAsync(vendor, model);
        await Task.Delay(300);
        await StatusNotificationAsync(evseId, 1, Ocpp201.ConnectorStatus.Available);
        await Task.Delay(300);

        var tx = Guid.NewGuid().ToString("N");
        await NotifyEVChargingNeedsDcAsync(evseId, (int)currentA, (int)voltageV);
        await TransactionStartedAsync(tx, evseId, idToken);
        await Task.Delay(300);
        await StatusNotificationAsync(evseId, 1, Ocpp201.ConnectorStatus.Occupied);

        decimal energy = startEnergyKwh;
        for (var i = 1; i <= sampleCount; i++)
        {
            await Task.Delay(sampleIntervalMs);
            energy += powerKw * (sampleIntervalMs / 3_600_000m);
            var mv = new Ocpp201.MeterValue(DateTime.UtcNow, new[]
            {
                new Ocpp201.SampledValue(powerKw,  Measurand: "Power.Active.Import",           UnitOfMeasure: "kW"),
                new Ocpp201.SampledValue(voltageV, Measurand: "Voltage",                       UnitOfMeasure: "V"),
                new Ocpp201.SampledValue(currentA, Measurand: "Current.Import",                UnitOfMeasure: "A"),
                new Ocpp201.SampledValue(energy,   Measurand: "Energy.Active.Import.Register", UnitOfMeasure: "kWh"),
            });
            await TransactionUpdatedAsync(tx, evseId, i + 1, meterValues: new[] { mv });
        }

        await TransactionEndedAsync(tx, evseId, sampleCount + 2, Ocpp201.TriggerReason.EVDeparted);
        await Task.Delay(300);
        await StatusNotificationAsync(evseId, 1, Ocpp201.ConnectorStatus.Available);
    }
}
