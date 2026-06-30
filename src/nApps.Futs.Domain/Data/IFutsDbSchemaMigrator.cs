using System.Threading.Tasks;

namespace nApps.Futs.Data;

public interface IFutsDbSchemaMigrator
{
    Task MigrateAsync();
}
