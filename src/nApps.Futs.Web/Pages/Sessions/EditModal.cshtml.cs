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

public class EditModalModel : AbpPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateChargingSessionDto Session { get; set; } = new();

    public List<SelectListItem> Stations { get; set; } = new();
    public List<SelectListItem> Chargers { get; set; } = new();

    private readonly IChargingSessionAppService _sessionAppService;
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<Charger, Guid> _chargerRepository;

    public EditModalModel(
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
        var dto = await _sessionAppService.GetAsync(Id);

        Session = new CreateUpdateChargingSessionDto
        {
            CustomerId = dto.CustomerId,
            VehicleId = dto.VehicleId,
            VendorId = dto.VendorId,
            StationId = dto.StationId,
            ChargerId = dto.ChargerId,
            ConnectorId = dto.ConnectorId,
            TransactionId = dto.TransactionId,
            AuthorizationId = dto.AuthorizationId,
            StartTime = dto.StartTime,
            StopTime = dto.StopTime,
            MeterStartWh = dto.MeterStartWh,
            MeterStopWh = dto.MeterStopWh,
            EnergyKwh = dto.EnergyKwh,
            DurationSeconds = dto.DurationSeconds,
            Cost = dto.Cost,
            Currency = dto.Currency,
            TariffId = dto.TariffId,
            PaymentStatus = dto.PaymentStatus,
            SessionStatus = dto.SessionStatus,
            Remarks = dto.Remarks
        };

        var stations = await _stationRepository.GetListAsync();
        Stations = stations.Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();

        var chargers = await _chargerRepository.GetListAsync();
        Chargers = chargers.Select(x => new SelectListItem(x.ChargerCode, x.Id.ToString())).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _sessionAppService.UpdateAsync(Id, Session);
        return NoContent();
    }
}