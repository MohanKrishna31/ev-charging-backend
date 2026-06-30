using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nApps.Futs.Permissions;
using nApps.Futs.VendorProfiles;

namespace nApps.Futs.Web.Pages.VendorProfile;

[Authorize(FutsPermissions.VendorProfile.Manage)]
public class IndexModel : FutsPageModel
{
    [BindProperty]
    public VendorProfileDto VendorProfile { get; set; } = new();

    private readonly IVendorProfileAppService _vendorProfileAppService;

    public IndexModel(IVendorProfileAppService vendorProfileAppService)
    {
        _vendorProfileAppService = vendorProfileAppService;
    }

    public async Task OnGetAsync()
    {
        VendorProfile = await _vendorProfileAppService.GetAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _vendorProfileAppService.UpdateAsync(VendorProfile);

        Alerts.Success(L["VendorProfileSaved"]);

        return Page();
    }
}
