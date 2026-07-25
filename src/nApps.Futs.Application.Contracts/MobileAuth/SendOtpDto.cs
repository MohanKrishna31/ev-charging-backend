using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.MobileAuth;

public class SendOtpDto
{
    [Required]
    [StringLength(15)]
    public string MobileNumber { get; set; } = string.Empty;
}
