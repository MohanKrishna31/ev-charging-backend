using Volo.Abp.Modularity;

namespace nApps.Futs;

[DependsOn(
    typeof(FutsApplicationModule),
    typeof(FutsDomainTestModule)
)]
public class FutsApplicationTestModule : AbpModule
{

}
