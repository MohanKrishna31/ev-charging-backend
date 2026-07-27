using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace nApps.Futs.MobileAuth;

public interface IMobileAuthAppService : IApplicationService
{
    Task<SendOtpResultDto> SendOtpAsync(SendOtpDto input);

    Task<AuthUserDto> GetMeAsync();

    Task LogoutAsync();
}