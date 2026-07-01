using System.Security.Cryptography;
using System.Text;

namespace EvCharging.Cms.Api.Services;

public sealed class ChargerAuthService
{
    private readonly IConfiguration _configuration;
    public ChargerAuthService(IConfiguration configuration) => _configuration = configuration;

    public bool Validate(string chargePointId, string? authorizationHeader)
    {
        if (string.IsNullOrWhiteSpace(authorizationHeader) || !authorizationHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase)) return false;
        var expected = _configuration[$"Chargers:Secrets:{chargePointId}"];
        if (string.IsNullOrEmpty(expected)) return false;
        try
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(authorizationHeader[6..].Trim()));
            var idx = decoded.IndexOf(':');
            if (idx <= 0) return false;
            var user = decoded[..idx];
            var pass = decoded[(idx + 1)..];
            if (!string.Equals(user, chargePointId, StringComparison.Ordinal)) return false;
            var a = Encoding.UTF8.GetBytes(pass);
            var b = Encoding.UTF8.GetBytes(expected);
            return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
        }
        catch { return false; }
    }
}
