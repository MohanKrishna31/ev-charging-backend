using nApps.Futs.MongoDB;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.MongoDB;
using Volo.Abp.MongoDB;
using MongoDB.Driver;

namespace nApps.Futs.Customers;

public class CustomerMongoDbRepository : MongoDbRepository<FutsMongoDbContext, Customer, Guid>,
      ICustomerRepository
{
    public CustomerMongoDbRepository(IMongoDbContextProvider<FutsMongoDbContext> dbContextProvider): base(dbContextProvider)
    {
    }

    public async Task<Customer?> FindByIdentityUserIdAsync(Guid identityUserId)
    {
        var collection = await GetCollectionAsync();

        return await collection.Find(x => x.IdentityUserId == identityUserId).FirstOrDefaultAsync();
    }

    public async Task<Customer?> FindByMobileAsync(string mobile)
    {
        var collection = await GetCollectionAsync();

        return await collection.Find(x => x.MobileNumber == mobile).FirstOrDefaultAsync();
    }

    public async Task<Customer?> FindByReferralCodeAsync(string referralCode)
    {
        var collection = await GetCollectionAsync();

        return await collection.Find(x => x.ReferralCode == referralCode).FirstOrDefaultAsync();
    }
}
