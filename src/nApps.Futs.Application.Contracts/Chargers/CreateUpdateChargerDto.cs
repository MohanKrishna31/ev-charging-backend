using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.Chargers;

public class CreateUpdateChargerDto
{
    [Required]
    public Guid StationId { get; set; }

    [Required]
    [StringLength(ChargerConsts.MaxChargerCodeLength)]
    public string ChargerCode { get; set; } = string.Empty;

    [StringLength(ChargerConsts.MaxSerialNumberLength)]
    public string? SerialNumber { get; set; }

    [StringLength(ChargerConsts.MaxModelLength)]
    public string? Model { get; set; }

    [StringLength(ChargerConsts.MaxManufacturerLength)]
    public string? Manufacturer { get; set; }

    [StringLength(ChargerConsts.MaxFirmwareLength)]
    public string? Firmware { get; set; }

    public ChargerProtocol Protocol { get; set; } = ChargerProtocol.None;

    public ChargerNetwork Network { get; set; } = ChargerNetwork.None;

    public ChargerStatus Status { get; set; } = ChargerStatus.Active;

    [StringLength(ChargerConsts.MaxOtherInfoJsonLength)]
    public string? OtherInfoJson { get; set; }

    public List<CreateUpdateConnectorDto> Connectors { get; set; } = new();
}
