using Microsoft.AspNetCore.Authorization;
using nApps.Futs.Customers;
using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace nApps.Futs.MobileAuth;

public class MobileAuthAppService : ApplicationService, IMobileAuthAppService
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

    [Authorize]
    public Task<AuthUserDto> GetMeAsync()
    {
        return Task.FromResult(new AuthUserDto
        {
            Id = CurrentUser.GetId(),
            UserName = CurrentUser.UserName ?? string.Empty,
            MobileNumber = CurrentUser.PhoneNumber ?? string.Empty,
            Roles = CurrentUser.Roles,
            TenantId = CurrentUser.TenantId
        });
    }

    [Authorize]
    public Task LogoutAsync()
    {
        return Task.CompletedTask;
    }
}