using System.Globalization;
using EvCharging.Cms.Api.Hubs;
using EvCharging.Core.Domain;
using EvCharging.Core.Ocpp;
using Microsoft.AspNetCore.SignalR;
using MongoDB.Driver;

namespace EvCharging.Cms.Api.Services;

public sealed class ChargingStateService
{
    private readonly MongoStore _store;
    private readonly IHubContext<ChargingHub> _hub;
    private readonly ILogger<ChargingStateService> _logger;
    private readonly decimal _defaultTariff;

    public ChargingStateService(MongoStore store, IHubContext<ChargingHub> hub, IConfiguration configuration, ILogger<ChargingStateService> logger)
    {
        _store = store;
        _hub = hub;
        _logger = logger;
        _defaultTariff = configuration.GetValue<decimal?>("Tariff:DefaultPerKwh") ?? 18m;
    }

    public async Task MarkOnlineAsync(string chargePointId, string? vendor = null, string? model = null, string? firmware = null, CancellationToken ct = default)
    {
        var update = Builders<ChargerDocument>.Update
            .Set(x => x.IsOnline, true)
            .Set(x => x.UpdatedUtc, DateTime.UtcNow)
            .Set(x => x.LastHeartbeatUtc, DateTime.UtcNow)
            .SetOnInsert(x => x.ChargePointId, chargePointId);
        if (vendor is not null) update = update.Set(x => x.Vendor, vendor);
        if (model is not null) update = update.Set(x => x.Model, model);
        if (firmware is not null) update = update.Set(x => x.FirmwareVersion, firmware);
        await _store.Chargers.UpdateOneAsync(x => x.ChargePointId == chargePointId, update, new UpdateOptions { IsUpsert = true }, ct);
        if (vendor is not null)
        {
            _logger.LogInformation("\ud83d\udfe2 [{CP}] Charger online  vendor={Vendor} model={Model} firmware={Fw}", chargePointId, vendor, model, firmware);
            await BroadcastAsync(chargePointId, "chargerOnline",
                new { chargePointId, vendor, model, firmware }, ct);
        }
    }

    public async Task MarkOfflineAsync(string chargePointId)
    {
        await _store.Chargers.UpdateOneAsync(
            x => x.ChargePointId == chargePointId,
            Builders<ChargerDocument>.Update.Set(x => x.IsOnline, false).Set(x => x.UpdatedUtc, DateTime.UtcNow));
        _logger.LogInformation("\ud83d\udd34 [{CP}] Charger offline", chargePointId);
        await BroadcastAsync(chargePointId, "chargerOffline", new { chargePointId });
    }

    public async Task<ConnectorDocument> ApplyOcpp16StatusAsync(string chargePointId, Ocpp16.StatusNotificationRequest r, CancellationToken ct)
    {
        var doc = await GetConnectorAsync(chargePointId, 0, r.ConnectorId, OcppConstants.Protocol16, ct);
        doc.Status = r.Status;
        doc.LastUpdatedUtc = r.Timestamp ?? DateTime.UtcNow;
        doc.IsVehicleConnected = r.Status is "Preparing" or "Charging" or "SuspendedEV" or "SuspendedEVSE" or "Finishing";
        doc.IsCurrentlyCharging = r.Status == "Charging" && HasEnergyFlowOrUnknown(doc);
        if (r.Status == "Available") ClearConnector(doc);
        await SaveConnectorAsync(doc, ct);
        await PublishAsync(chargePointId, doc, ct);
        return doc;
    }

    public async Task<int> ApplyOcpp16StartAsync(string chargePointId, Ocpp16.StartTransactionRequest r, CancellationToken ct)
    {
        var tx = Random.Shared.Next(100000, 999999);
        var meterStart = WhToKwh(r.MeterStart);
        var doc = await GetConnectorAsync(chargePointId, 0, r.ConnectorId, OcppConstants.Protocol16, ct);
        doc.HasActiveTransaction = true;
        doc.IsVehicleConnected = true;
        doc.TransactionId = tx.ToString(CultureInfo.InvariantCulture);
        doc.EnergyKwh = meterStart;
        doc.LastUpdatedUtc = r.Timestamp;
        await SaveConnectorAsync(doc, ct);
        await _store.Sessions.InsertOneAsync(new ChargingSessionDocument
        {
            ChargePointId = chargePointId,
            ConnectorId = r.ConnectorId,
            TransactionId = doc.TransactionId,
            IdTag = r.IdTag,
            StartedUtc = r.Timestamp,
            MeterStartKwh = meterStart,
            Status = "Active"
        }, cancellationToken: ct);
        _logger.LogInformation("🔋 [{CP}] Session STARTED  connector={Conn} idTag={Tag} meterStart={Meter} kWh  txId={TxId}",
            chargePointId, r.ConnectorId, r.IdTag, meterStart, tx);
        await BroadcastAsync(chargePointId, "sessionStarted",
            new { chargePointId, transactionId = tx.ToString(), connectorId = r.ConnectorId, idTag = r.IdTag, startedUtc = r.Timestamp, meterStartKwh = meterStart });
        await PublishAsync(chargePointId, doc, ct);
        return tx;
    }

    public async Task ApplyOcpp16StopAsync(string chargePointId, Ocpp16.StopTransactionRequest r, CancellationToken ct)
    {
        var tx = r.TransactionId.ToString(CultureInfo.InvariantCulture);
        var meterStop = WhToKwh(r.MeterStop);
        var session = await _store.Sessions.Find(x => x.ChargePointId == chargePointId && x.TransactionId == tx && x.EndedUtc == null).FirstOrDefaultAsync(ct);
        if (session is not null)
        {
            decimal? energy = session.MeterStartKwh.HasValue ? Math.Max(0, meterStop - session.MeterStartKwh.Value) : null;
            await _store.Sessions.UpdateOneAsync(x => x.Id == session.Id, Builders<ChargingSessionDocument>.Update
                .Set(x => x.EndedUtc, r.Timestamp)
                .Set(x => x.MeterStopKwh, meterStop)
                .Set(x => x.EnergyKwh, energy)
                .Set(x => x.EstimatedCost, energy.HasValue ? Math.Round(energy.Value * _defaultTariff, 2) : null)
                .Set(x => x.Status, "Completed")
                .Set(x => x.StopReason, r.Reason), cancellationToken: ct);
        }
        var connector = await _store.Connectors.Find(x => x.ChargePointId == chargePointId && x.TransactionId == tx).FirstOrDefaultAsync(ct);
        if (connector is not null)
        {
            connector.HasActiveTransaction = false;
            connector.IsCurrentlyCharging = false;
            connector.TransactionId = null;
            connector.EnergyKwh = meterStop;
            connector.LastUpdatedUtc = r.Timestamp;
            await SaveConnectorAsync(connector, ct);
            await PublishAsync(chargePointId, connector, ct);
        }
        if (session is not null)
        {
            var energy = session.MeterStartKwh.HasValue ? Math.Max(0, meterStop - session.MeterStartKwh.Value) : (decimal?)null;
            var cost   = energy.HasValue ? Math.Round(energy.Value * _defaultTariff, 2) : (decimal?)null;
            _logger.LogInformation(
                "🏁 [{CP}] Session ENDED  txId={TxId}  energy={Energy} kWh  cost=₹{Cost}  reason={Reason}",
                chargePointId, tx, energy, cost, r.Reason);            await BroadcastAsync(chargePointId, "sessionEnded",
                new { chargePointId, transactionId = tx, energyKwh = energy, estimatedCost = cost, reason = r.Reason });        }
    }

    public async Task ApplyOcpp16MeterAsync(string chargePointId, Ocpp16.MeterValuesRequest r, CancellationToken ct)
    {
        var doc = await GetConnectorAsync(chargePointId, 0, r.ConnectorId, OcppConstants.Protocol16, ct);
        if (r.TransactionId.HasValue)
        {
            doc.TransactionId = r.TransactionId.Value.ToString(CultureInfo.InvariantCulture);
            doc.HasActiveTransaction = true;
            doc.IsVehicleConnected = true;
        }
        foreach (var mv in r.MeterValue)
        {
            var reading = new MeterReadingDocument { ChargePointId = chargePointId, ConnectorId = r.ConnectorId, TransactionId = doc.TransactionId, TimestampUtc = mv.Timestamp };
            foreach (var s in mv.SampledValue)
            {
                if (!decimal.TryParse(s.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var v)) continue;
                ApplySample(doc, reading, s.Measurand, s.Unit, v);
            }
            await _store.MeterReadings.InsertOneAsync(reading, cancellationToken: ct);
            doc.LastUpdatedUtc = mv.Timestamp;
        }
        doc.IsCurrentlyCharging = doc.Status == "Charging" && HasEnergyFlow(doc);
        _logger.LogDebug("📊 [{CP}] Meter  connector={Conn}  power={Power} kW  current={Amp} A  energy={Energy} kWh",
            chargePointId, r.ConnectorId, doc.CurrentPowerKw, doc.CurrentAmp, doc.EnergyKwh);
        await SaveConnectorAsync(doc, ct);
        await PublishAsync(chargePointId, doc, ct);
    }

    public async Task<ConnectorDocument> ApplyOcpp201StatusAsync(string chargePointId, Ocpp201.StatusNotificationRequest r, CancellationToken ct)
    {
        var doc = await GetConnectorAsync(chargePointId, r.EvseId, r.ConnectorId, OcppConstants.Protocol201, ct);
        doc.Status = r.ConnectorStatus;
        doc.IsVehicleConnected = r.ConnectorStatus == "Occupied";
        doc.LastUpdatedUtc = r.Timestamp;
        if (r.ConnectorStatus == "Available") ClearConnector(doc);
        await SaveConnectorAsync(doc, ct);
        await PublishAsync(chargePointId, doc, ct);
        return doc;
    }

    public async Task ApplyOcpp201TransactionEventAsync(string chargePointId, Ocpp201.TransactionEventRequest r, CancellationToken ct)
    {
        var evseId = r.Evse?.Id ?? 1;
        var doc = await GetConnectorAsync(chargePointId, evseId, 1, OcppConstants.Protocol201, ct);
        doc.TransactionId = r.TransactionInfo.TransactionId;
        doc.HasActiveTransaction = r.EventType != "Ended";
        doc.IsVehicleConnected = r.EventType != "Ended";
        doc.Status = r.TransactionInfo.ChargingState ?? doc.Status;
        doc.LastUpdatedUtc = r.Timestamp;
        doc.IsCurrentlyCharging = r.TransactionInfo.ChargingState == "Charging" && HasEnergyFlowOrUnknown(doc);

        if (r.EventType == "Started")
        {
            var existing = await _store.Sessions.Find(x => x.ChargePointId == chargePointId && x.TransactionId == r.TransactionInfo.TransactionId).FirstOrDefaultAsync(ct);
            if (existing is null)
            {
                var newSession = new ChargingSessionDocument { ChargePointId = chargePointId, EvseId = evseId, ConnectorId = 1, TransactionId = r.TransactionInfo.TransactionId, IdTag = r.IdToken?.IdToken, StartedUtc = r.Timestamp, Status = "Active" };
                await _store.Sessions.InsertOneAsync(newSession, cancellationToken: ct);
                await BroadcastAsync(chargePointId, "sessionStarted",
                    new { chargePointId, transactionId = r.TransactionInfo.TransactionId, evseId, idTag = r.IdToken?.IdToken, startedUtc = r.Timestamp });
            }
        }
        if (r.MeterValue is not null) await ApplyOcpp201MeterValuesToDocAsync(chargePointId, doc, r.MeterValue, ct);
        if (r.EventType == "Ended")
        {
            doc.IsCurrentlyCharging = false;
            await _store.Sessions.UpdateOneAsync(x => x.ChargePointId == chargePointId && x.TransactionId == r.TransactionInfo.TransactionId && x.EndedUtc == null, Builders<ChargingSessionDocument>.Update.Set(x => x.EndedUtc, r.Timestamp).Set(x => x.Status, "Completed"), cancellationToken: ct);
            await BroadcastAsync(chargePointId, "sessionEnded",
                new { chargePointId, transactionId = r.TransactionInfo.TransactionId, reason = r.TriggerReason });
        }
        await SaveConnectorAsync(doc, ct);
        await PublishAsync(chargePointId, doc, ct);
    }

    public async Task ApplyOcpp201MeterAsync(string chargePointId, Ocpp201.MeterValuesRequest r, CancellationToken ct)
    {
        var doc = await GetConnectorAsync(chargePointId, r.EvseId, 1, OcppConstants.Protocol201, ct);
        await ApplyOcpp201MeterValuesToDocAsync(chargePointId, doc, r.MeterValue, ct);
        doc.IsCurrentlyCharging = doc.Status == "Charging" && HasEnergyFlow(doc);
        _logger.LogDebug("📊 [{CP}] Meter (2.0.1)  evse={Evse}  power={Power} kW  current={Amp} A  energy={Energy} kWh",
            chargePointId, r.EvseId, doc.CurrentPowerKw, doc.CurrentAmp, doc.EnergyKwh);
        await SaveConnectorAsync(doc, ct);
        await PublishAsync(chargePointId, doc, ct);
    }

    private async Task ApplyOcpp201MeterValuesToDocAsync(string chargePointId, ConnectorDocument doc, IReadOnlyList<Ocpp201.MeterValue> values, CancellationToken ct)
    {
        foreach (var mv in values)
        {
            var reading = new MeterReadingDocument { ChargePointId = chargePointId, EvseId = doc.EvseId, ConnectorId = doc.ConnectorId, TransactionId = doc.TransactionId, TimestampUtc = mv.Timestamp };
            foreach (var s in mv.SampledValue) ApplySample(doc, reading, s.Measurand, s.UnitOfMeasure, s.Value);
            await _store.MeterReadings.InsertOneAsync(reading, cancellationToken: ct);
            doc.LastUpdatedUtc = mv.Timestamp;
        }
    }

    private static void ApplySample(ConnectorDocument doc, MeterReadingDocument reading, string? measurand, string? unit, decimal value)
    {
        var m = measurand ?? "Energy.Active.Import.Register";
        if (m.Contains("Power", StringComparison.OrdinalIgnoreCase)) { doc.CurrentPowerKw = ToKw(value, unit); reading.PowerKw = doc.CurrentPowerKw; }
        else if (m.Contains("Current", StringComparison.OrdinalIgnoreCase)) { doc.CurrentAmp = value; reading.CurrentAmp = value; }
        else if (m.Contains("Voltage", StringComparison.OrdinalIgnoreCase)) reading.Voltage = value;
        else if (m.Contains("Energy", StringComparison.OrdinalIgnoreCase)) { doc.EnergyKwh = ToKwh(value, unit); reading.EnergyKwh = doc.EnergyKwh; }
    }

    private async Task<ConnectorDocument> GetConnectorAsync(string cp, int evse, int connector, string protocol, CancellationToken ct)
    {
        var doc = await _store.Connectors.Find(x => x.ChargePointId == cp && x.EvseId == evse && x.ConnectorId == connector).FirstOrDefaultAsync(ct);
        return doc ?? new ConnectorDocument { ChargePointId = cp, EvseId = evse, ConnectorId = connector, Protocol = protocol };
    }

    private Task SaveConnectorAsync(ConnectorDocument doc, CancellationToken ct) => _store.Connectors.ReplaceOneAsync(x => x.ChargePointId == doc.ChargePointId && x.EvseId == doc.EvseId && x.ConnectorId == doc.ConnectorId, doc, new ReplaceOptions { IsUpsert = true }, ct);

    // Push connector state to the charger-specific group AND the global "all" group
    public async Task PublishAsync(string chargePointId, ConnectorDocument doc, CancellationToken ct = default)
    {
        var group = ChargingHub.GroupName(chargePointId);
        await Task.WhenAll(
            _hub.Clients.Group(group).SendAsync("connectorStateChanged", doc, ct),
            _hub.Clients.All.SendAsync("connectorStateChanged", doc, ct));
    }

    // Broadcast a named event to the charger group and all clients
    public async Task BroadcastAsync(string chargePointId, string eventName, object payload, CancellationToken ct = default)
    {
        await _hub.Clients.All.SendAsync(eventName, payload, ct);
    }

    private static void ClearConnector(ConnectorDocument d) { d.IsVehicleConnected = false; d.IsCurrentlyCharging = false; d.HasActiveTransaction = false; d.TransactionId = null; d.CurrentPowerKw = null; d.CurrentAmp = null; }
    private static bool HasEnergyFlow(ConnectorDocument d) => (d.CurrentPowerKw ?? 0) > 0 || (d.CurrentAmp ?? 0) > 0;
    private static bool HasEnergyFlowOrUnknown(ConnectorDocument d) => d.CurrentPowerKw is null && d.CurrentAmp is null || HasEnergyFlow(d);
    private static decimal WhToKwh(int wh) => wh / 1000m;
    private static decimal ToKw(decimal v, string? unit) => string.Equals(unit, "W", StringComparison.OrdinalIgnoreCase) ? v / 1000m : v;
    private static decimal ToKwh(decimal v, string? unit) => string.Equals(unit, "Wh", StringComparison.OrdinalIgnoreCase) ? v / 1000m : v;
}
