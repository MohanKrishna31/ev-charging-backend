using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nApps.Futs.Chargers;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp;
using nApps.Futs.Web.Ocpp;
using nApps.Futs.Permissions;

namespace nApps.Futs.Web.Ocpp;

[Authorize(FutsPermissions.Chargers.Default)]
[Route("api/ocpp/command")]
public class OcppCommandController : AbpController
{
    private const double DefaultTargetEnergyWh = 40000.0;
    private readonly ChargerConnectionRegistry _registry;
    private readonly IRepository<Charger, Guid> _chargerRepository;

    public OcppCommandController(
        ChargerConnectionRegistry registry,
        IRepository<Charger, Guid> chargerRepository)
    {
        _registry = registry;
        _chargerRepository = chargerRepository;
    }

    [HttpGet("{chargePointId}/status")]
    public async Task<OcppConnectionStatusDto> GetConnectionStatusAsync(string chargePointId)
    {
        var normalizedChargePointId = (chargePointId ?? string.Empty).Trim();
        var charger = await _chargerRepository.FirstOrDefaultAsync(x => x.ChargerCode == normalizedChargePointId);
        if (charger is null)
        {
            return new OcppConnectionStatusDto(chargePointId, false, null);
        }

        var connection = _registry.Get(normalizedChargePointId);
        return new OcppConnectionStatusDto(chargePointId, connection != null, connection?.Protocol);
    }

    [HttpGet("{chargePointId}/details")]
    public async Task<ActionResult<OcppChargerDetailsDto>> GetChargerDetailsAsync(string chargePointId)
    {
        var normalizedChargePointId = (chargePointId ?? string.Empty).Trim();
        var charger = await _chargerRepository.FirstOrDefaultAsync(x => x.ChargerCode == normalizedChargePointId);
        if (charger is null)
        {
            return NotFound();
        }

        var connection = _registry.Get(normalizedChargePointId);
        var connectorDetails = charger.Connectors.Select(connector => new OcppConnectorDetailsDto(
            connector.ConnectorNo,
            (int)connector.Status,
            connector.Voltage,
            connector.Current,
            connector.MaxPower,
            connector.Tariff,
            connector.QrImageBase64,
            connector.LastMeterEnergyWh,
            connector.LastMeterPowerW,
            connector.LastMeterCurrentA,
            connector.LastMeterVoltageV,
            connector.TargetEnergyWh ?? (connector.LastMeterEnergyWh.HasValue ? DefaultTargetEnergyWh : null),
            connector.LastMeterTimestamp)).ToList();

        var details = new OcppChargerDetailsDto(
            charger.ChargerCode,
            charger.StationName,
            connection != null,
            connection?.Protocol,
            connectorDetails);

        return Ok(details);
    }

    [HttpPost("{chargePointId}/request-start-transaction")]
    public async Task<RemoteOcppCommandResponseDto> RequestStartTransactionAsync(string chargePointId, RemoteStartTransactionDto input)
    {
        var payload = new
        {
            connectorId = input.ConnectorNo,
            idTag = input.IdTag ?? "RFID001",
            meterStart = input.MeterStartWh,
            timestamp = DateTime.UtcNow
        };
        return await SendCommandAsync(chargePointId, payload, "RequestStartTransaction", "RemoteStartTransaction");
    }

    [HttpPost("{chargePointId}/request-stop-transaction")]
    public async Task<RemoteOcppCommandResponseDto> RequestStopTransactionAsync(string chargePointId, RemoteStopTransactionDto input)
    {
        var payload = new
        {
            connectorId = input.ConnectorNo,
            transactionId = input.TransactionId,
            meterStop = input.MeterStopWh,
            reason = input.Reason ?? "Local",
            timestamp = DateTime.UtcNow
        };
        return await SendCommandAsync(chargePointId, payload, "RequestStopTransaction", "RemoteStopTransaction");
    }

    [HttpPost("{chargePointId}/unlock-connector")]
    public async Task<RemoteOcppCommandResponseDto> UnlockConnectorAsync(string chargePointId, RemoteConnectorDto input)
    {
        var payload = new
        {
            connectorId = input.ConnectorNo
        };
        return await SendCommandAsync(chargePointId, payload, "UnlockConnector", "UnlockConnector");
    }

    [HttpPost("{chargePointId}/change-availability")]
    public async Task<RemoteOcppCommandResponseDto> ChangeAvailabilityAsync(string chargePointId, ChangeAvailabilityDto input)
    {
        var payload = new
        {
            connectorId = input.ConnectorNo,
            type = input.AvailabilityType ?? "Operative"
        };
        return await SendCommandAsync(chargePointId, payload, "ChangeAvailability", "ChangeAvailability");
    }

    [HttpPost("{chargePointId}/data-transfer")]
    public async Task<RemoteOcppCommandResponseDto> DataTransferAsync(string chargePointId, DataTransferDto input)
    {
        var payload = new
        {
            vendorId = input.VendorId ?? "com.example",
            messageId = input.MessageId,
            data = input.Data
        };
        return await SendCommandAsync(chargePointId, payload, "DataTransfer", "DataTransfer");
    }

    private async Task<RemoteOcppCommandResponseDto> SendCommandAsync(string chargePointId, object payload, string action201, string action16)
    {
        var normalizedChargePointId = (chargePointId ?? string.Empty).Trim();
        var connection = _registry.Get(normalizedChargePointId);
        if (connection is null)
        {
            throw new AbpException($"Charger '{chargePointId}' is not connected by OCPP.");
        }

        var action = connection.Protocol == OcppConstants.Protocol201 ? action201 : action16;
        var response = await connection.SendAsync(action, payload);
        return new RemoteOcppCommandResponseDto(action, response);
    }
}
