using nApps.Futs.Localization;
using Volo.Abp.Application.Services;

namespace nApps.Futs;

/* Inherit your application services from this class.
 */
public abstract class FutsAppService : ApplicationService
{
    protected FutsAppService()
    {
        LocalizationResource = typeof(FutsResource);
    }
}
