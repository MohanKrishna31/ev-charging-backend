using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using nApps.Futs.Authorization;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Services;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace nApps.Futs.MobileAuth;

public class MobileIdentityService :DomainService,IMobileIdentityService,ITransientDependency
{
    private readonly IdentityUserManager _userManager;
    private readonly ICurrentTenant _currentTenant;

    public MobileIdentityService(IdentityUserManager userManager,ICurrentTenant currentTenant)
    {
        _userManager = userManager;
        _currentTenant = currentTenant;
    }

    public async Task<IdentityUser> FindOrCreateAsync(string mobileNumber)
    {
        if (string.IsNullOrWhiteSpace(mobileNumber))
        {
            throw new BusinessException(FutsDomainErrorCodes.MobileNumberRequired);
        }

        using (_currentTenant.Change(null))
        {
            // Find existing customer by phone number
            var existingUser = await _userManager.FindByNameAsync(mobileNumber);

            if (existingUser != null)
            {
                return existingUser;
            }
            //Technical email for Db purpose, never show to user, never send email to this address, only for internal use
            var email = IdentityEmailHelper.Create(mobileNumber);

            // Create new IdentityUser
            var user = new IdentityUser(GuidGenerator.Create(),userName: mobileNumber,email: email, tenantId: null);

            user.SetPhoneNumber(mobileNumber, confirmed: true);

            (await _userManager.CreateAsync(user)).CheckErrors();

            (await _userManager.AddToRoleAsync(user, FutsRoles.Customer)).CheckErrors();

            return user;
        }
    }
}