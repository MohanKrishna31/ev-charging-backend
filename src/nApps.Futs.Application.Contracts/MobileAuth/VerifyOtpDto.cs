using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.MobileAuth;

public class VerifyOtpDto
{
    [Required]
    [StringLength(15)]
    public string MobileNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(6)]
    public string Otp { get; set; } = string.Empty;

    public string? DeviceId { get; set; }

    public string? DeviceName { get; set; }

    public string? FcmToken { get; set; }
}