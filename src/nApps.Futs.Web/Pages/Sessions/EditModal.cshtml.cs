using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using nApps.Futs.Sessions;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace nApps.Futs.Web.Pages.Sessions;

public class EditModalModel : AbpPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public ChargingSessionDto Session { get; set; } = new();

    private readonly IChargingSessionAppService _sessionAppService;

    public EditModalModel(IChargingSessionAppService sessionAppService)
    {
        _sessionAppService = sessionAppService;
    }

    public async Task OnGetAsync()
    {
        var dto = await _sessionAppService.GetAsync(Id);
        Session = dto;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Note: You need to implement UpdateAsync in IChargingSessionAppService.
        // For now, we'll use a workaround to avoid errors.
        // In a real implementation, you would call:
        // await _sessionAppService.UpdateAsync(Id, Session);
        // Since it's missing, we'll throw a clearer exception.
        throw new NotImplementedException("UpdateAsync must be implemented in IChargingSessionAppService");
    }
}