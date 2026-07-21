using System;
using Volo.Abp.Application.Dtos;

namespace nApps.Futs.Sessions;

public class ChargingSessionDto : FullAuditedEntityDto<Guid>
{
    public Guid? CustomerId { get; set; }
    public Guid? VehicleId { get; set; }
    public Guid? VendorId { get; set; }
    public Guid? StationId { get; set; }
    public Guid? ChargerId { get; set; }
    public int ConnectorId { get; set; }
    public string? TransactionId { get; set; }
    public string? AuthorizationId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? StopTime { get; set; }
    public long MeterStartWh { get; set; }
    public long? MeterStopWh { get; set; }
    public decimal EnergyKwh { get; set; }
    public int DurationSeconds { get; set; }
    public decimal Cost { get; set; }
    public string? Currency { get; set; }
    public string? TariffId { get; set; }
    public ChargingPaymentStatus PaymentStatus { get; set; }
    public ChargingSessionStatus SessionStatus { get; set; }
    public string? Remarks { get; set; }
}