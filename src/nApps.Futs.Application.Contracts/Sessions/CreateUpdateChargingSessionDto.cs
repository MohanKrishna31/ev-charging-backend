using System;
using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.Sessions;

public class CreateUpdateChargingSessionDto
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

    [Required(ErrorMessage = "Connector is required")]
    public int ConnectorId { get; set; }

    [Required(ErrorMessage = "Transaction ID is required")]
    [StringLength(50, ErrorMessage = "Transaction ID cannot exceed 50 characters")]
    public string? TransactionId { get; set; }

    [StringLength(50, ErrorMessage = "Authorization ID cannot exceed 50 characters")]
    public string? AuthorizationId { get; set; }

    [Required(ErrorMessage = "Start time is required")]
    public DateTime StartTime { get; set; }

    public DateTime? StopTime { get; set; }

    [Required(ErrorMessage = "Meter start is required")]
    public long MeterStartWh { get; set; }

    public long? MeterStopWh { get; set; }

    public decimal EnergyKwh { get; set; }

    public int DurationSeconds { get; set; }

    public decimal Cost { get; set; }

    [StringLength(3, ErrorMessage = "Currency cannot exceed 3 characters")]
    public string? Currency { get; set; }

    [StringLength(50, ErrorMessage = "Tariff ID cannot exceed 50 characters")]
    public string? TariffId { get; set; }

    public ChargingPaymentStatus PaymentStatus { get; set; } = ChargingPaymentStatus.Pending;

    public ChargingSessionStatus SessionStatus { get; set; } = ChargingSessionStatus.Preparing;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }
}