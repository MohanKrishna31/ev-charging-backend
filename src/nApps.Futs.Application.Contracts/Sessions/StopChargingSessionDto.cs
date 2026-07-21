using System;

namespace nApps.Futs.Sessions;

public class StopChargingSessionDto
{
    public Guid Id { get; set; }          // needed to identify which session
    public DateTime StopTime { get; set; }
    public long MeterStopWh { get; set; }
    public decimal EnergyKwh { get; set; }
    public int DurationSeconds { get; set; }
    public decimal Cost { get; set; }
    public ChargingPaymentStatus PaymentStatus { get; set; }
    public ChargingSessionStatus SessionStatus { get; set; }
    public string? Remarks { get; set; }
}