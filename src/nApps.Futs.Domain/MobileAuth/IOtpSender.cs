using System.Threading.Tasks;

namespace nApps.Futs.MobileAuth;

public interface IOtpSender
{
    Task SendAsync(string mobileNumber, string otp);
}