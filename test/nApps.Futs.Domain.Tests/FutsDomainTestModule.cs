using Volo.Abp.Modularity;

namespace nApps.Futs;

[DependsOn(
    typeof(FutsDomainModule),
    typeof(FutsTestBaseModule)
)]
public class FutsDomainTestModule : AbpModule
{

}
