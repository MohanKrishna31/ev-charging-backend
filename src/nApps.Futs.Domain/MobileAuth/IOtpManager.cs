using System.Threading.Tasks;

namespace nApps.Futs.MobileAuth;

public interface IOtpManager
{
    Task<string> GenerateAsync(string mobileNumber);

    Task<bool> ValidateAsync(string mobileNumber, string otp);

    Task InvalidateAsync(string mobileNumber);

    Task ResendAsync(string mobileNumber);
}