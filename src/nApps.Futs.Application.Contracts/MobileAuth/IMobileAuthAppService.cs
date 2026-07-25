using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace nApps.Futs.MobileAuth;

public interface IMobileAuthAppService : IApplicationService
{
    Task<SendOtpResultDto> SendOtpAsync(SendOtpDto input);

    Task<LoginResultDto> VerifyOtpAsync(VerifyOtpDto input);

    Task<LoginResultDto> RefreshAsync(RefreshTokenDto input);

    Task<AuthUserDto> GetMeAsync();

    Task LogoutAsync();
}