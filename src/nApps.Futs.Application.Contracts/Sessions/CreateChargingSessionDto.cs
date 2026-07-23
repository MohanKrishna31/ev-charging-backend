using System;
namespace nApps.Futs.Sessions;

public class CreateChargingSessionDto
{
    public Guid? CustomerId { get; set; }

    public Guid? VehicleId { get; set; }

    public Guid? VendorId { get; set; }

    public Guid? StationId { get; set; }

    public Guid? ChargerId { get; set; }

    public int ConnectorId { get; set; }

    public string? TransactionId { get; set; }

    public long MeterStartWh { get; set; }

    public string? Currency { get; set; }

    public string? TariffId { get; set; }

    public string? Remarks { get; set; }
}
