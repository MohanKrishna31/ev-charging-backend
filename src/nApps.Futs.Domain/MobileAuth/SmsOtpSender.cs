using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace nApps.Futs.MobileAuth;

public class SmsOtpSender : IOtpSender, ITransientDependency
{
    private readonly ILogger<SmsOtpSender> _logger;

    public SmsOtpSender(ILogger<SmsOtpSender> logger)
    {
        _logger = logger;
    }
    public Task SendAsync(string mobileNumber, string otp)
    {
        _logger.LogInformation("OTP for {Mobile}: {Otp}", mobileNumber,otp);

        return Task.CompletedTask;
    }
}