using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace nApps.Futs.Data;

/* This is used if database provider does't define
 * IFutsDbSchemaMigrator implementation.
 */
public class NullFutsDbSchemaMigrator : IFutsDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
