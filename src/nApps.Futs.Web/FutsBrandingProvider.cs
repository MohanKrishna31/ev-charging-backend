using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using nApps.Futs.Localization;

namespace nApps.Futs.Web;

[Dependency(ReplaceServices = true)]
public class FutsBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<FutsResource> _localizer;

    public FutsBrandingProvider(IStringLocalizer<FutsResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => "Future Under The Sun";
}
