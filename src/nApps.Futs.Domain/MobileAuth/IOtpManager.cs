using System.Threading.Tasks;

namespace nApps.Futs.MobileAuth;

public interface IOtpManager
{
    Task<string> GenerateAsync(string mobileNumber);

    Task ValidateAsync(string mobileNumber, string otp);

}