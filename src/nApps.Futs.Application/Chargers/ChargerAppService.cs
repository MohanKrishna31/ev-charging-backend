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

        var query = queryable
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(query);
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        return new PagedResultDto<ChargerDto>(totalCount, items.Select(MapToChargerDto).ToList());
    }

    [Authorize(FutsPermissions.Chargers.Create)]
    public async Task<ChargerDto> CreateAsync(CreateUpdateChargerDto input)
    {
        EnsureTenantContext();

        var station = await _stationRepository.GetAsync(input.StationId);
        EnsureTenantScopedAccess(station);

        var charger = ObjectMapper.Map<CreateUpdateChargerDto, Charger>(input);
        charger.TenantId = CurrentTenant.Id;
        charger.SetStationInfo(station);

        charger.Connectors = charger.Connectors
            .Where(x => x.ConnectorNo > 0)
            .ToList();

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

        if (charger.StationId != input.StationId)
        {
            var station = await _stationRepository.GetAsync(input.StationId);
            EnsureTenantScopedAccess(station);
            charger.SetStationInfo(station);
        }

        ObjectMapper.Map(input, charger);

        if (charger.StationId != input.StationId)
        {
            var station = await _stationRepository.GetAsync(input.StationId);
            charger.SetStationInfo(station);
        }

        charger.Connectors = charger.Connectors
            .Where(x => x.ConnectorNo > 0)
            .ToList();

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
        return ObjectMapper.Map<Charger, ChargerDto>(charger);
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
        {
            throw new AbpAuthorizationException("Charger is tenant scoped and not available for this tenant.");
        }
    }

    private void EnsureTenantScopedAccess(Station station)
    {
        var tenantId = EnsureTenantContext();
        if (station.TenantId != tenantId)
        {
            throw new AbpAuthorizationException("Station is tenant scoped and not available for this tenant.");
        }
    }

    private Guid EnsureTenantContext()
    {
        if (!CurrentTenant.Id.HasValue)
        {
            throw new AbpAuthorizationException("Chargers are tenant scoped and not available for host context.");
        }
        return CurrentTenant.Id.Value;
    }
}
