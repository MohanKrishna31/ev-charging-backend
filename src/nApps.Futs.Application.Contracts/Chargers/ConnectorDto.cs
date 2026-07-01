using System;
using nApps.Futs.Chargers;

namespace nApps.Futs.Chargers;

public class ConnectorDto
{
    public Guid ChargerId { get; set; }

    public int ConnectorNo { get; set; }

    public ConnectorType ConnectorType { get; set; }

    public PowerType PowerType { get; set; }

    public int? Voltage { get; set; }

    public int? Current { get; set; }

    public int? MaxPower { get; set; }

    public string? Tariff { get; set; }

    public ConnectorStatus Status { get; set; }
}
