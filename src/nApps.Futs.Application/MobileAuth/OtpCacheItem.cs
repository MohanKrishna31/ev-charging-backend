using System;

namespace nApps.Futs.MobileAuth;

[Serializable]
public class OtpCacheItem
{
    public string Otp { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime ExpireAt { get; set; }

    public DateTime? LastSentAt { get; set; }

    public int Attempts { get; set; }

    public int ResendCount { get; set; }

    public bool Verified { get; set; }
}