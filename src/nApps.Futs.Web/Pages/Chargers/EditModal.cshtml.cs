using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;
using Volo.Abp.Domain.Repositories;
using nApps.Futs.Chargers;
using nApps.Futs.Stations;

namespace nApps.Futs.Web.Pages.Chargers;

public class EditModalModel : AbpPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateChargerDto Charger { get; set; } = new();

    [BindProperty]
    public string? ConnectorsJson { get; set; }

    public List<SelectListItem> Stations { get; set; } = new();

    private readonly IChargerAppService _chargerAppService;
    private readonly IRepository<Station, Guid> _stationRepository;

    public EditModalModel(
        IChargerAppService chargerAppService,
        IRepository<Station, Guid> stationRepository)
    {
        _chargerAppService = chargerAppService;
        _stationRepository = stationRepository;
    }

    public async Task OnGetAsync()
    {
        var chargerDto = await _chargerAppService.GetAsync(Id);
        Charger = ObjectMapper.Map<ChargerDto, CreateUpdateChargerDto>(chargerDto);

        var stations = await _stationRepository.GetListAsync();
        Stations = stations.Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        ConnectorsJson = JsonSerializer.Serialize(Charger.Connectors ?? new List<CreateUpdateConnectorDto>(), options);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!string.IsNullOrWhiteSpace(ConnectorsJson))
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                Charger.Connectors = JsonSerializer.Deserialize<List<CreateUpdateConnectorDto>>(ConnectorsJson, options) ?? new List<CreateUpdateConnectorDto>();
            }
            catch
            {
                Charger.Connectors = new List<CreateUpdateConnectorDto>();
            }
        }

        await _chargerAppService.UpdateAsync(Id, Charger);
        return NoContent();
    }
}
