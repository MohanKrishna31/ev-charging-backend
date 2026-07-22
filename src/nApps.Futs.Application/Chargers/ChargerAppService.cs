using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using nApps.Futs.Permissions;
using nApps.Futs.Stations;
using QRCoder;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using System.Linq.Dynamic.Core;
using Volo.Abp; // for UserFriendlyException

namespace nApps.Futs.Chargers;

[Authorize(FutsPermissions.Chargers.Default)]
public class ChargerAppService : FutsAppService, IChargerAppService
{
    private readonly IRepository<Charger, Guid> _repository;
    private readonly IRepository<Station, Guid> _stationRepository;

    public ChargerAppService(
        IRepository<Charger, Guid> repository,
        IRepository<Station, Guid> stationRepository)
    {
        _repository = repository;
        _stationRepository = stationRepository;
    }

    public async Task<ChargerDto> GetAsync(Guid id)
    {
        var charger = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(charger);
        return MapToChargerDto(charger);
    }

    public async Task<PagedResultDto<ChargerDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var queryable = await _repository.GetQueryableAsync();
        queryable = queryable.OrderBy(x => x.ChargerCode);

        var items = await AsyncExecuter.ToListAsync(queryable.Skip(input.SkipCount).Take(input.MaxResultCount));
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        return new PagedResultDto<ChargerDto>(totalCount, items.Select(MapToChargerDto).ToList());
    }

    [Authorize(FutsPermissions.Chargers.Create)]
    public async Task<ChargerDto> CreateAsync(CreateUpdateChargerDto input)
    {
        EnsureTenantContext();

        // Validate that connectors list is not empty
        if (input.Connectors == null || input.Connectors.Count == 0)
            throw new UserFriendlyException("At least one connector is required.");

        // Validate Station exists
        Station station;
        try
        {
            station = await _stationRepository.GetAsync(input.StationId);
        }
        catch
        {
            throw new UserFriendlyException("The specified station does not exist.");
        }
        EnsureTenantScopedAccess(station);

        // Map DTO to entity using Mapperly
        var mapper = new FutsCreateUpdateChargerDtoToChargerMapper();
        var charger = mapper.Map(input);

        charger.TenantId = CurrentTenant.Id;
        charger.SetStationInfo(station);

        // Filter connectors with ConnectorNo > 0
        charger.Connectors = charger.Connectors
            .Where(x => x.ConnectorNo > 0)
            .ToList();

        if (charger.Connectors.Count == 0)
            throw new UserFriendlyException("At least one connector with a valid Connector No is required.");

        foreach (var connector in charger.Connectors)
        {
            connector.ChargerId = charger.Id;
            PopulateQrData(charger, connector);
        }

        await _repository.InsertAsync(charger, autoSave: true);
        return MapToChargerDto(charger);
    }

    [Authorize(FutsPermissions.Chargers.Edit)]
    public async Task<ChargerDto> UpdateAsync(Guid id, CreateUpdateChargerDto input)
    {
        var charger = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(charger);

        if (input.Connectors == null || input.Connectors.Count == 0)
            throw new UserFriendlyException("At least one connector is required.");

        if (charger.StationId != input.StationId)
        {
            Station station;
            try
            {
                station = await _stationRepository.GetAsync(input.StationId);
            }
            catch
            {
                throw new UserFriendlyException("The specified station does not exist.");
            }
            EnsureTenantScopedAccess(station);
            charger.SetStationInfo(station);
        }

        // Map DTO to existing entity using Mapperly
        var mapper = new FutsCreateUpdateChargerDtoToChargerMapper();
        mapper.Map(input, charger);

        charger.Connectors = charger.Connectors
            .Where(x => x.ConnectorNo > 0)
            .ToList();

        if (charger.Connectors.Count == 0)
            throw new UserFriendlyException("At least one connector with a valid Connector No is required.");

        foreach (var connector in charger.Connectors)
        {
            connector.ChargerId = charger.Id;
            PopulateQrData(charger, connector);
        }

        await _repository.UpdateAsync(charger, autoSave: true);
        return MapToChargerDto(charger);
    }

    [Authorize(FutsPermissions.Chargers.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var charger = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(charger);
        await _repository.DeleteAsync(charger, autoSave: true);
    }

    public async Task<ListResultDto<ChargerDto>> GetByStationAsync(Guid stationId)
    {
        var queryable = await _repository.GetQueryableAsync();
        var query = queryable.Where(x => x.StationId == stationId);
        var items = await AsyncExecuter.ToListAsync(query);
        return new ListResultDto<ChargerDto>(items.Select(MapToChargerDto).ToList());
    }

    private ChargerDto MapToChargerDto(Charger charger)
    {
        // Map Entity to DTO using Mapperly
        var mapper = new FutsChargerToChargerDtoMapper();
        return mapper.Map(charger);
    }

    private void PopulateQrData(Charger charger, Connector connector)
    {
        var tenantId = CurrentTenant.Id?.ToString("D") ?? "host";
        var payload = $"tenant:{tenantId};station:{charger.StationId};charger:{charger.Id};connector:{connector.ConnectorNo}";
        connector.QrPayload = payload;

        var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrCodeData);
        connector.QrImageBase64 = Convert.ToBase64String(qrCode.GetGraphic(20));
    }

    private void EnsureTenantScopedAccess(Charger charger)
    {
        var tenantId = EnsureTenantContext();
        if (charger.TenantId != tenantId)
            throw new AbpAuthorizationException("Charger is tenant scoped.");
    }

    private void EnsureTenantScopedAccess(Station station)
    {
        var tenantId = EnsureTenantContext();
        if (station.TenantId != tenantId)
            throw new AbpAuthorizationException("Station is tenant scoped.");
    }

    private Guid EnsureTenantContext()
    {
        if (!CurrentTenant.Id.HasValue)
            throw new AbpAuthorizationException("Chargers are tenant scoped.");
        return CurrentTenant.Id.Value;
    }
}