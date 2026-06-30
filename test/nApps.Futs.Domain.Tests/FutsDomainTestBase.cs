using Volo.Abp.Modularity;

namespace nApps.Futs;

/* Inherit from this class for your domain layer tests. */
public abstract class FutsDomainTestBase<TStartupModule> : FutsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
