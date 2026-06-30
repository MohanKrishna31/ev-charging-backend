using Volo.Abp.Modularity;

namespace nApps.Futs;

public abstract class FutsApplicationTestBase<TStartupModule> : FutsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
