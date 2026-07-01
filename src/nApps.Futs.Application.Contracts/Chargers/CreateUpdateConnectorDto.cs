using System;
using System.ComponentModel.DataAnnotations;
using nApps.Futs.Chargers;

namespace nApps.Futs.Chargers;

public class CreateUpdateConnectorDto
{
    public Guid ChargerId { get; set; }

    [Range(1, int.MaxValue)]
    public int ConnectorNo { get; set; }

    public ConnectorType ConnectorType { get; set; } = ConnectorType.Unknown;

    public PowerType PowerType { get; set; } = PowerType.Unknown;

    public int? Voltage { get; set; }

    public int? Current { get; set; }

    public int? MaxPower { get; set; }

    public double? TargetEnergyWh { get; set; }

    [StringLength(ChargerConsts.MaxConnectorTariffLength)]
    public string? Tariff { get; set; }

    public string? QrPayload { get; set; }

    public string? QrImageBase64 { get; set; }

    public ConnectorStatus Status { get; set; } = ConnectorStatus.Unknown;
}
