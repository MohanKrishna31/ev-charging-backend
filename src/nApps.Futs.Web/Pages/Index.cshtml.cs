using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using nApps.Futs.Chargers;
using nApps.Futs.Web.Ocpp;
using Volo.Abp.Domain.Repositories;

namespace nApps.Futs.Web.Pages;

public class IndexModel : FutsPageModel
{
    private readonly IRepository<Charger, Guid> _chargerRepository;
    private readonly ChargerConnectionRegistry _connectionRegistry;

    public int TotalChargers { get; set; }
    public int TotalConnectors { get; set; }
    public int AvailableConnectors { get; set; }
    public int ChargingConnectors { get; set; }
    public int FaultConnectors { get; set; }
    public int OutOfServiceConnectors { get; set; }
    public int ConnectedChargePoints { get; set; }

    public IndexModel(
        IRepository<Charger, Guid> chargerRepository,
        ChargerConnectionRegistry connectionRegistry)
    {
        _chargerRepository = chargerRepository;
        _connectionRegistry = connectionRegistry;
    }

    public async Task OnGetAsync()
    {
        var chargers = await _chargerRepository.GetListAsync();

        TotalChargers = chargers.Count;
        TotalConnectors = chargers.Sum(x => x.Connectors?.Count ?? 0);
        AvailableConnectors = chargers.Sum(x => x.Connectors.Count(c => c.Status == ConnectorStatus.Available));
        ChargingConnectors = chargers.Sum(x => x.Connectors.Count(c => c.Status == ConnectorStatus.Charging));
        FaultConnectors = chargers.Sum(x => x.Connectors.Count(c => c.Status == ConnectorStatus.Fault));
        OutOfServiceConnectors = chargers.Sum(x => x.Connectors.Count(c => c.Status == ConnectorStatus.OutOfService));
        ConnectedChargePoints = _connectionRegistry.ConnectedIds.Count;
    }
}

