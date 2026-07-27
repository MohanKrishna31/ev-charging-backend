using nApps.Futs.Customers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace nApps.Futs.MobileAuth;

public class MobileLoginManager :IMobileLoginManager,ITransientDependency
{
    private readonly IOtpManager _otpManager;
    private readonly IMobileIdentityService _identityService;
    private readonly CustomerManager _customerManager;

    public MobileLoginManager(IOtpManager otpManager,IMobileIdentityService identityService, CustomerManager customerManager)
    {
        _otpManager = otpManager;
        _identityService = identityService;
        _customerManager = customerManager;
    }

    public async Task<IdentityUser> LoginAsync(string mobileNumber,string otp)
    {
        await _otpManager.ValidateAsync(mobileNumber,otp);

        var user = await _identityService.FindOrCreateAsync(mobileNumber);

        await _customerManager.FindOrCreateAsync(user.Id, mobileNumber);

        return user;
    }
}
