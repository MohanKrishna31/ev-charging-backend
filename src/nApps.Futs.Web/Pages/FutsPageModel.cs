using nApps.Futs.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace nApps.Futs.Web.Pages;

public abstract class FutsPageModel : AbpPageModel
{
    protected FutsPageModel()
    {
        LocalizationResourceType = typeof(FutsResource);
    }
}
