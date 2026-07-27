using System;
using System.Collections.Generic;
using System.Text;

namespace nApps.Futs.MobileAuth;

public static class IdentityEmailHelper
{
    public const string Domain = "identity.evlane.local";

    public static string Create(string mobileNumber)
    {
        return $"{mobileNumber}@{Domain}";
    }
}
