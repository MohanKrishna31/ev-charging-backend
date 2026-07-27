namespace nApps.Futs;

public static class FutsDomainErrorCodes
{
    public const string OtpNotFound = "OtpNotFound";

    public const string OtpExpired = "OtpExpired";

    public const string InvalidOtp = "InvalidOtp";

    public const string OtpAttemptsExceeded = "OtpAttemptsExceeded";

    public const string OtpCooldown = "OtpCooldown";

    public const string MobileNumberRequired = "Mobile number is required.";

    public const string ValidNumber = "Please enter valid number.";
}