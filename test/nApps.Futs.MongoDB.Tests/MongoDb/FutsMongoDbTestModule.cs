using System;
using Volo.Abp.Data;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;

namespace nApps.Futs.MongoDB;

[DependsOn(
    typeof(FutsApplicationTestModule),
    typeof(FutsMongoDbModule)
)]
public class FutsMongoDbTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = FutsMongoDbFixture.GetRandomConnectionString();
        });
    }
}
