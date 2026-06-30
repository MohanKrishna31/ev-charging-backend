using nApps.Futs.MongoDB;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace nApps.Futs.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(FutsMongoDbModule),
    typeof(FutsApplicationContractsModule)
)]
public class FutsDbMigratorModule : AbpModule
{
}
