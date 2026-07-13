using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace nApps.Futs.Sessions;

public class ChargingSession : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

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

    // Meter values in Wh
    public long MeterStartWh { get; set; }

    public long? MeterStopWh { get; set; }

    // Energy in kWh (calculated/updated)
    public decimal EnergyKwh { get; set; }

    public int DurationSeconds { get; set; }

    public decimal Cost { get; set; }

    public string? Currency { get; set; }

    public string? TariffId { get; set; }

    public ChargingPaymentStatus PaymentStatus { get; set; }

    public ChargingSessionStatus SessionStatus { get; set; }

    public string? Remarks { get; set; }

    public ChargingSession()
    {
    }

    public ChargingSession(Guid id, Guid? stationId, Guid? chargerId, int connectorId, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        StationId = stationId;
        ChargerId = chargerId;
        ConnectorId = connectorId;
        StartTime = DateTime.UtcNow;
        SessionStatus = ChargingSessionStatus.Preparing;
    }
}
