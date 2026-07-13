using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using nApps.Futs.Sessions;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace nApps.Futs.Web.Pages.Sessions;

public class CreateModalModel : AbpPageModel
{
    [BindProperty]
    public CreateChargingSessionDto Session { get; set; } = new();

    private readonly IChargingSessionAppService _sessionAppService;

    public CreateModalModel(IChargingSessionAppService sessionAppService)
    {
        _sessionAppService = sessionAppService;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _sessionAppService.StartAsync(Session);
        return NoContent();
    }
}