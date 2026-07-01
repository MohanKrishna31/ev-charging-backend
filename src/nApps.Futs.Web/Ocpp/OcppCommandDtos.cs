using System;
using System.Collections.Generic;
using System.Text.Json;

namespace nApps.Futs.Web.Ocpp;

public sealed record RemoteStartTransactionDto(int ConnectorNo, int MeterStartWh = 0, string? IdTag = null);
public sealed record RemoteStopTransactionDto(int ConnectorNo, int TransactionId, int MeterStopWh = 0, string? Reason = null);
public sealed record RemoteConnectorDto(int ConnectorNo);
public sealed record ChangeAvailabilityDto(int ConnectorNo, string? AvailabilityType = null);
public sealed record DataTransferDto(string? VendorId = null, string? MessageId = null, string? Data = null);
public sealed record RemoteOcppCommandResponseDto(string Action, JsonElement Result);
public sealed record OcppConnectionStatusDto(string ChargePointId, bool IsConnected, string? Protocol);
public sealed record OcppConnectorDetailsDto(
    int ConnectorNo,
    int Status,
    int? Voltage,
    int? Current,
    int? MaxPower,
    string? Tariff,
    string? QrImageBase64,
    double? LastMeterEnergyWh,
    double? LastMeterPowerW,
    double? LastMeterCurrentA,
    double? LastMeterVoltageV,
    double? TargetEnergyWh,
    DateTime? LastMeterTimestamp);
public sealed record OcppChargerDetailsDto(
    string ChargerCode,
    string? StationName,
    bool IsConnected,
    string? Protocol,
    IReadOnlyList<OcppConnectorDetailsDto> Connectors);
