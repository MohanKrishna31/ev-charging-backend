using System;
using System.Collections.Generic;
using System.Text;

namespace nApps.Futs.MobileAuth;

public class OtpValidationResult
{
    public bool Success { get; set; }

    public string MobileNumber { get; set; } = string.Empty;
}