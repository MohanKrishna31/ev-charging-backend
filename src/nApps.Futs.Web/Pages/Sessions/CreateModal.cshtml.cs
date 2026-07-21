using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;
using Volo.Abp.Domain.Repositories;
using nApps.Futs.Sessions;
using nApps.Futs.Stations;
using nApps.Futs.Chargers;

namespace nApps.Futs.Web.Pages.Sessions;

public class CreateModalModel : AbpPageModel
{
    [BindProperty]
    public CreateUpdateChargingSessionDto Session { get; set; } = new();

    public List<SelectListItem> Stations { get; set; } = new();
    public List<SelectListItem> Chargers { get; set; } = new();

    private readonly IChargingSessionAppService _sessionAppService;
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<Charger, Guid> _chargerRepository;

    public CreateModalModel(
        IChargingSessionAppService sessionAppService,
        IRepository<Station, Guid> stationRepository,
        IRepository<Charger, Guid> chargerRepository)
    {
        _sessionAppService = sessionAppService;
        _stationRepository = stationRepository;
        _chargerRepository = chargerRepository;
    }

    public async Task OnGetAsync()
    {
        var stations = await _stationRepository.GetListAsync();
        Stations = stations.Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();

        var chargers = await _chargerRepository.GetListAsync();
        Chargers = chargers.Select(x => new SelectListItem(x.ChargerCode, x.Id.ToString())).ToList();

        Session.StartTime = DateTime.UtcNow;
        Session.SessionStatus = ChargingSessionStatus.Preparing;
        Session.PaymentStatus = ChargingPaymentStatus.Pending;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _sessionAppService.StartAsync(Session);
        return NoContent();
    }
}