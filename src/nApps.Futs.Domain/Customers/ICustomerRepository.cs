using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace nApps.Futs.Customers;

public interface ICustomerRepository : IRepository<Customer, Guid>
{
    Task<Customer?> FindByIdentityUserIdAsync(Guid identityUserId);

    Task<Customer?> FindByMobileAsync(string mobile);

    Task<Customer?> FindByReferralCodeAsync(string referralCode);
}