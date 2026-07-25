using System;
using System.Collections.Generic;
using System.Text;

namespace nApps.Futs.MobileAuth;

public class SendOtpResultDto
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;
    public string? Otp { get; set; }   // Temporary - Development only
}
