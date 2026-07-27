namespace nApps.Futs.MobileAuth;

public class OtpOptions
{
    public int Length { get; set; } = 6;

    public int ExpiryMinutes { get; set; } = 5;

    public int MaxAttempts { get; set; } = 5;

    public int ResendCooldownSeconds { get; set; } = 30;

    public int MaxResends { get; set; } = 5;

    public int LockMinutes { get; set; } = 15;
}