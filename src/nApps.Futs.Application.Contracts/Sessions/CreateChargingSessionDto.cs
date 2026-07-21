using System;
using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.Sessions;

public class CreateChargingSessionDto
{
    [Required(ErrorMessage = "Customer is required")]
    public Guid? CustomerId { get; set; }

    [Required(ErrorMessage = "Vehicle is required")]
    public Guid? VehicleId { get; set; }

    [Required(ErrorMessage = "Vendor is required")]
    public Guid? VendorId { get; set; }

    [Required(ErrorMessage = "Station is required")]
    public Guid? StationId { get; set; }

    [Required(ErrorMessage = "Charger is required")]
    public Guid? ChargerId { get; set; }

    [Required(ErrorMessage = "Connector ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Connector ID must be greater than 0")]
    public int ConnectorId { get; set; }

    [Required(ErrorMessage = "Transaction ID is required")]
    public string? TransactionId { get; set; }

    [Required(ErrorMessage = "Meter Start is required")]
    [Range(0, long.MaxValue, ErrorMessage = "Meter Start must be greater than or equal to 0")]
    public long MeterStartWh { get; set; }

    [Required(ErrorMessage = "Currency is required")]
    public string? Currency { get; set; }

    [Required(ErrorMessage = "Tariff ID is required")]
    public string? TariffId { get; set; }

    [Required(ErrorMessage = "Remarks are required")]
    public string? Remarks { get; set; }
}
