using System;
namespace nApps.Futs.Sessions;

public class StopChargingSessionDto
{
    public Guid Id { get; set; }

    public long MeterStopWh { get; set; }

    public DateTime StopTime { get; set; }

    public string? Remarks { get; set; }
}
