using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Identity;

namespace nApps.Futs.MobileAuth;

public interface IMobileIdentityService
{
    Task<IdentityUser> FindOrCreateAsync(string mobileNumber);
}