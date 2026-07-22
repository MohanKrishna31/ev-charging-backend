using System;
using System.ComponentModel.DataAnnotations;
using nApps.Futs.Chargers;

namespace nApps.Futs.Chargers;

public class CreateUpdateConnectorDto
{
    // ChargerId is assigned dynamically in the backend application service logic
    public Guid ChargerId { get; set; }

    [Required(ErrorMessage = "Connector Number is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Connector Number must be greater than 0")]
    public int ConnectorNo { get; set; }

    [Required(ErrorMessage = "Connector Type is required")]
    public ConnectorType ConnectorType { get; set; } = ConnectorType.Unknown;

    [Required(ErrorMessage = "Power Type is required")]
    public PowerType PowerType { get; set; } = PowerType.Unknown;

    [Range(0, 1500, ErrorMessage = "Voltage must be between 0 and 1500")]
    public int? Voltage { get; set; }

    [Range(0, 1000, ErrorMessage = "Current must be between 0 and 1000")]
    public int? Current { get; set; }

    [Range(0, 500, ErrorMessage = "Max Power must be between 0 and 500")]
    public int? MaxPower { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Target Energy must be greater than 0")]
    public double? TargetEnergyWh { get; set; }

    [StringLength(ChargerConsts.MaxConnectorTariffLength, ErrorMessage = "Tariff cannot exceed {1} characters")]
    public string? Tariff { get; set; }

    // QrPayload and QrImageBase64 are generated automatically on the backend
    public string? QrPayload { get; set; }
    public string? QrImageBase64 { get; set; }

    [Required(ErrorMessage = "Connector Status is required")]
    public ConnectorStatus Status { get; set; } = ConnectorStatus.Unknown;
}