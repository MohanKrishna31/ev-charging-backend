using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EvCharging.Core.Domain;

public sealed class ChargerDocument
{
    [BsonId] public ObjectId Id { get; set; }
    public string ChargePointId { get; set; } = string.Empty;
    public string? Vendor { get; set; }
    public string? Model { get; set; }
    public string? FirmwareVersion { get; set; }
    public bool IsOnline { get; set; }
    public DateTime? LastHeartbeatUtc { get; set; }
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}

public sealed class ConnectorDocument
{
    [BsonId] public ObjectId Id { get; set; }
    public string ChargePointId { get; set; } = string.Empty;
    public int EvseId { get; set; }
    public int ConnectorId { get; set; }
    public string Protocol { get; set; } = string.Empty;
    public string Status { get; set; } = "Unknown";
    public bool IsVehicleConnected { get; set; }
    public bool IsCurrentlyCharging { get; set; }
    public bool HasActiveTransaction { get; set; }
    public string? TransactionId { get; set; }
    public decimal? CurrentPowerKw { get; set; }
    public decimal? CurrentAmp { get; set; }
    public decimal? EnergyKwh { get; set; }
    public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;
}

public sealed class ChargingSessionDocument
{
    [BsonId] public ObjectId Id { get; set; }
    public string ChargePointId { get; set; } = string.Empty;
    public int EvseId { get; set; }
    public int ConnectorId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? IdTag { get; set; }
    public DateTime StartedUtc { get; set; }
    public DateTime? EndedUtc { get; set; }
    public decimal? MeterStartKwh { get; set; }
    public decimal? MeterStopKwh { get; set; }
    public decimal? EnergyKwh { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string Status { get; set; } = "Active";
    public string? StopReason { get; set; }
}

public sealed class MeterReadingDocument
{
    [BsonId] public ObjectId Id { get; set; }
    public string ChargePointId { get; set; } = string.Empty;
    public int EvseId { get; set; }
    public int ConnectorId { get; set; }
    public string? TransactionId { get; set; }
    public DateTime TimestampUtc { get; set; }
    public decimal? PowerKw { get; set; }
    public decimal? CurrentAmp { get; set; }
    public decimal? Voltage { get; set; }
    public decimal? EnergyKwh { get; set; }
}

public sealed class OcppMessageLogDocument
{
    [BsonId] public ObjectId Id { get; set; }
    public string ChargePointId { get; set; } = string.Empty;
    public string Protocol { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string RawJson { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
