using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace nApps.Futs.MobileAuth;

public class MobileAuthAppService : ApplicationService,IMobileAuthAppService
{
    private readonly IOtpManager _otpManager;

    public MobileAuthAppService(IOtpManager otpManager)
    {
        _otpManager = otpManager;
    }
    public async Task<SendOtpResultDto> SendOtpAsync(SendOtpDto input)
    {
        var otp = await _otpManager.GenerateAsync(input.MobileNumber);

        return new SendOtpResultDto
        {
            Success = true,
            Message = "OTP sent successfully.",
            Otp = otp   // Development only
        };
    }

    public Task<LoginResultDto> VerifyOtpAsync(VerifyOtpDto input)
    {
        throw new System.NotImplementedException();
    }

    public Task<LoginResultDto> RefreshAsync(RefreshTokenDto input)
    {
        throw new System.NotImplementedException();
    }

    public Task<AuthUserDto> GetMeAsync()
    {
        throw new System.NotImplementedException();
    }

    public Task LogoutAsync()
    {
        throw new System.NotImplementedException();
    }
}