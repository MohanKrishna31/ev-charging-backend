using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using nApps.Futs.Chargers;
using Volo.Abp.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace nApps.Futs.Web.Ocpp;

public sealed class OcppStateService
{
    private readonly IRepository<Charger, Guid> _chargerRepository;
    private readonly ILogger<OcppStateService> _logger;

    public OcppStateService(
        IRepository<Charger, Guid> chargerRepository,
        ILogger<OcppStateService> logger)
    {
        _chargerRepository = chargerRepository;
        _logger = logger;
    }

    public async Task ApplyBootNotificationAsync(string chargePointId, string? vendor, string? model, string? firmware)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP boot notification received for unknown charger '{ChargePointId}'", chargePointId);
            return;
        }

        charger.Manufacturer = vendor ?? charger.Manufacturer;
        charger.Model = model ?? charger.Model;
        charger.Firmware = firmware ?? charger.Firmware;
        charger.Status = ChargerStatus.Active;

        await _chargerRepository.UpdateAsync(charger, autoSave: true);
    }

    public async Task ApplyOcpp16StatusAsync(string chargePointId, Ocpp16.StatusNotificationRequest request)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP status notification received for unknown charger '{ChargePointId}'", chargePointId);
            return;
        }

        var connector = FindOrCreateConnector(charger, request.ConnectorId);
        connector.Status = MapConnectorStatus(request.Status);

        if (request.Status == Ocpp16.ConnectorStatus.Faulted || request.Status == Ocpp16.ConnectorStatus.Unavailable)
        {
            charger.Status = ChargerStatus.Faulted;
        }
        else if (request.Status == Ocpp16.ConnectorStatus.Available || request.Status == Ocpp16.ConnectorStatus.Preparing)
        {
            charger.Status = ChargerStatus.Active;
        }

        await _chargerRepository.UpdateAsync(charger, autoSave: true);
    }

    public async Task ApplyOcpp201StatusAsync(string chargePointId, Ocpp201.StatusNotificationRequest request)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP 2.0.1 status notification received for unknown charger '{ChargePointId}'", chargePointId);
            return;
        }

        var connector = FindOrCreateConnector(charger, request.ConnectorId);
        connector.Status = MapConnectorStatus(request.ConnectorStatus);

        if (request.ConnectorStatus == Ocpp201.ConnectorStatus.Faulted || request.ConnectorStatus == Ocpp201.ConnectorStatus.Unavailable)
        {
            charger.Status = ChargerStatus.Faulted;
        }
        else if (request.ConnectorStatus == Ocpp201.ConnectorStatus.Available || request.ConnectorStatus == Ocpp201.ConnectorStatus.Preparing)
        {
            charger.Status = ChargerStatus.Active;
        }

        await _chargerRepository.UpdateAsync(charger, autoSave: true);
    }

    public async Task<int> ApplyOcpp16StartTransactionAsync(string chargePointId, Ocpp16.StartTransactionRequest request)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP StartTransaction received for unknown charger '{ChargePointId}'", chargePointId);
            return 1;
        }

        var connector = FindOrCreateConnector(charger, request.ConnectorId);
        connector.Status = ConnectorStatus.Charging;
        charger.Status = ChargerStatus.Active;

        await _chargerRepository.UpdateAsync(charger, autoSave: true);
        return GenerateTransactionId();
    }

    public async Task ApplyOcpp16StopTransactionAsync(string chargePointId, Ocpp16.StopTransactionRequest request)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP StopTransaction received for unknown charger '{ChargePointId}'", chargePointId);
            return;
        }

        var connector = FindOrCreateConnector(charger, request.TransactionId);
        connector.Status = ConnectorStatus.Available;
        charger.Status = ChargerStatus.Active;

        await _chargerRepository.UpdateAsync(charger, autoSave: true);
    }

    public async Task ApplyOcpp16MeterValuesAsync(string chargePointId, Ocpp16.MeterValuesRequest request)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP MeterValues received for unknown charger '{ChargePointId}'", chargePointId);
            return;
        }

        var connector = FindOrCreateConnector(charger, request.ConnectorId);
        if (request.TransactionId.HasValue)
        {
            connector.Status = ConnectorStatus.Charging;
            charger.Status = ChargerStatus.Active;
        }

        ApplyMeterValues(connector, request.MeterValue);
        await _chargerRepository.UpdateAsync(charger, autoSave: true);
    }

    public async Task ApplyOcpp201TransactionEventAsync(string chargePointId, Ocpp201.TransactionEventRequest request)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP TransactionEvent received for unknown charger '{ChargePointId}'", chargePointId);
            return;
        }

        var connectorId = request.ConnectorId ?? 1;
        var connector = FindOrCreateConnector(charger, connectorId);

        if (string.Equals(request.EventType, "Started", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(request.EventType, "Updated", StringComparison.OrdinalIgnoreCase))
        {
            connector.Status = ConnectorStatus.Charging;
            charger.Status = ChargerStatus.Active;
        }
        else if (string.Equals(request.EventType, "Ended", StringComparison.OrdinalIgnoreCase))
        {
            connector.Status = ConnectorStatus.Available;
            charger.Status = ChargerStatus.Active;
        }

        await _chargerRepository.UpdateAsync(charger, autoSave: true);
    }

    public async Task ApplyOcpp201MeterValuesAsync(string chargePointId, Ocpp201.MeterValuesRequest request)
    {
        var charger = await FindChargerByChargePointIdAsync(chargePointId);
        if (charger is null)
        {
            _logger.LogWarning("OCPP 2.0.1 MeterValues received for unknown charger '{ChargePointId}'", chargePointId);
            return;
        }

        var connectorId = request.EvseId;
        var connector = FindOrCreateConnector(charger, connectorId);
        connector.Status = ConnectorStatus.Charging;
        charger.Status = ChargerStatus.Active;

        ApplyMeterValues(connector, request.MeterValue);
        await _chargerRepository.UpdateAsync(charger, autoSave: true);
    }

    private static void ApplyMeterValues(Connector connector, IReadOnlyList<Ocpp16.MeterValue> values)
    {
        var sample = values?.LastOrDefault();
        if (sample is null)
        {
            return;
        }

        connector.LastMeterTimestamp = sample.Timestamp;
        foreach (var sampledValue in sample.SampledValue)
        {
            if (!double.TryParse(sampledValue.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
            {
                continue;
            }

            UpdateMeterSample(connector, sampledValue.Measurand, sampledValue.Unit, parsed);
        }
    }

    private static void ApplyMeterValues(Connector connector, IReadOnlyList<Ocpp201.MeterValue> values)
    {
        var sample = values?.LastOrDefault();
        if (sample is null)
        {
            return;
        }

        connector.LastMeterTimestamp = sample.Timestamp;
        foreach (var sampledValue in sample.SampledValue)
        {
            UpdateMeterSample(connector, sampledValue.Measurand, sampledValue.UnitOfMeasure, sampledValue.Value);
        }
    }

    private static void UpdateMeterSample(Connector connector, string measurand, string unit, double value)
    {
        switch (measurand)
        {
            case "Energy.Active.Import.Register":
            case "Energy.Active.Import.Interval":
                connector.LastMeterEnergyWh = value;
                break;
            case "Power.Active.Import":
            case "Power.Active.Import.Int":
                connector.LastMeterPowerW = value;
                break;
            case "Current.Import":
            case "Current.Import.Int":
                connector.LastMeterCurrentA = value;
                break;
            case "Voltage":
            case "Voltage.Instantaneous":
                connector.LastMeterVoltageV = value;
                break;
        }
    }

    private static int GenerateTransactionId()
    {
        return (int)(DateTime.UtcNow.Ticks % int.MaxValue);
    }

    private static ConnectorStatus MapConnectorStatus(string status)
    {
        return status switch
        {
            Ocpp16.ConnectorStatus.Available => ConnectorStatus.Available,
            Ocpp16.ConnectorStatus.Charging => ConnectorStatus.Charging,
            Ocpp16.ConnectorStatus.Faulted => ConnectorStatus.Fault,
            Ocpp16.ConnectorStatus.Unavailable => ConnectorStatus.OutOfService,
            Ocpp16.ConnectorStatus.Preparing => ConnectorStatus.Available,
            Ocpp16.ConnectorStatus.SuspendedEV => ConnectorStatus.Charging,
            Ocpp16.ConnectorStatus.SuspendedEVSE => ConnectorStatus.Charging,
            Ocpp16.ConnectorStatus.Finishing => ConnectorStatus.Charging,
            Ocpp16.ConnectorStatus.Reserved => ConnectorStatus.Available,
            _ => status switch
            {
                Ocpp201.ConnectorStatus.Available => ConnectorStatus.Available,
                Ocpp201.ConnectorStatus.Charging => ConnectorStatus.Charging,
                Ocpp201.ConnectorStatus.Faulted => ConnectorStatus.Fault,
                Ocpp201.ConnectorStatus.Unavailable => ConnectorStatus.OutOfService,
                Ocpp201.ConnectorStatus.Preparing => ConnectorStatus.Available,
                Ocpp201.ConnectorStatus.SuspendedEV => ConnectorStatus.Charging,
                Ocpp201.ConnectorStatus.SuspendedEVSE => ConnectorStatus.Charging,
                Ocpp201.ConnectorStatus.Finishing => ConnectorStatus.Charging,
                Ocpp201.ConnectorStatus.Reserved => ConnectorStatus.Available,
                _ => ConnectorStatus.Unknown,
            }
        };
    }

    private static Connector FindOrCreateConnector(Charger charger, int connectorId)
    {
        var connector = charger.Connectors.FirstOrDefault(x => x.ConnectorNo == connectorId);
        if (connector is null)
        {
            connector = new Connector(connectorId);
            connector.ChargerId = charger.Id;
            charger.Connectors.Add(connector);
        }
        return connector;
    }

    private Task<Charger?> FindChargerByChargePointIdAsync(string chargePointId)
    {
        var normalizedChargePointId = chargePointId?.Trim();
        return _chargerRepository.FirstOrDefaultAsync(x => x.ChargerCode.ToLower() == normalizedChargePointId.ToLower());
    }
}
