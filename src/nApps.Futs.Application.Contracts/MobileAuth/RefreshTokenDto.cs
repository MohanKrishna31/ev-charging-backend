using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.MobileAuth;

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}