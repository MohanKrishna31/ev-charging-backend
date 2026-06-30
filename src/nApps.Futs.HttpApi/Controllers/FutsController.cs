using nApps.Futs.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace nApps.Futs.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class FutsController : AbpControllerBase
{
    protected FutsController()
    {
        LocalizationResource = typeof(FutsResource);
    }
}
