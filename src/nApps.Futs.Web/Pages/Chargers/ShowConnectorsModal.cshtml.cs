using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;
using nApps.Futs.Chargers;

namespace nApps.Futs.Web.Pages.Chargers;

public class ShowConnectorsModalModel : AbpPageModel
{
    private readonly IChargerAppService _chargerAppService;

    public ChargerDto Charger { get; set; } = new();

    public ShowConnectorsModalModel(IChargerAppService chargerAppService)
    {
        _chargerAppService = chargerAppService;
    }

    public async Task OnGetAsync(Guid id)
    {
        Charger = await _chargerAppService.GetAsync(id);
    }
}
