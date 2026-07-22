using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.Chargers;

public class CreateUpdateChargerDto
{
    [Required(ErrorMessage = "Station is required")]
    public Guid StationId { get; set; }

    [Required(ErrorMessage = "Charger Code is required")]
    [StringLength(ChargerConsts.MaxChargerCodeLength, ErrorMessage = "Charger Code cannot exceed {1} characters")]
    public string ChargerCode { get; set; } = string.Empty;

    [StringLength(ChargerConsts.MaxSerialNumberLength, ErrorMessage = "Serial Number cannot exceed {1} characters")]
    public string? SerialNumber { get; set; }

    [StringLength(ChargerConsts.MaxModelLength, ErrorMessage = "Model cannot exceed {1} characters")]
    public string? Model { get; set; }

    [StringLength(ChargerConsts.MaxManufacturerLength, ErrorMessage = "Manufacturer cannot exceed {1} characters")]
    public string? Manufacturer { get; set; }

    [StringLength(ChargerConsts.MaxFirmwareLength, ErrorMessage = "Firmware cannot exceed {1} characters")]
    public string? Firmware { get; set; }

    [Required(ErrorMessage = "Protocol is required")]
    public ChargerProtocol Protocol { get; set; } = ChargerProtocol.None;

    [Required(ErrorMessage = "Network is required")]
    public ChargerNetwork Network { get; set; } = ChargerNetwork.None;

    [Required(ErrorMessage = "Status is required")]
    public ChargerStatus Status { get; set; } = ChargerStatus.Active;

    [StringLength(ChargerConsts.MaxOtherInfoJsonLength, ErrorMessage = "Other Info cannot exceed {1} characters")]
    public string? OtherInfoJson { get; set; }

    [Required(ErrorMessage = "At least one Connector is required")]
    [MinLength(1, ErrorMessage = "At least one Connector is required")]
    public List<CreateUpdateConnectorDto> Connectors { get; set; } = new();
}