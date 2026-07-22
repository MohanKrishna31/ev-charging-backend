using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using nApps.Futs.Permissions;
using nApps.Futs.Stations;
using nApps.Futs.Chargers;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using System.Linq.Dynamic.Core;
using Volo.Abp; // for UserFriendlyException

namespace nApps.Futs.Sessions;

[Authorize(FutsPermissions.Sessions.Default)]
public class ChargingSessionAppService : FutsAppService, IChargingSessionAppService
{
    private readonly IRepository<ChargingSession, Guid> _repository;
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<Charger, Guid> _chargerRepository;

    public ChargingSessionAppService(
        IRepository<ChargingSession, Guid> repository,
        IRepository<Station, Guid> stationRepository,
        IRepository<Charger, Guid> chargerRepository)
    {
        _repository = repository;
        _stationRepository = stationRepository;
        _chargerRepository = chargerRepository;
    }

    [Authorize(FutsPermissions.Sessions.Create)]
    public async Task<ChargingSessionDto> StartAsync(CreateUpdateChargingSessionDto input)
    {
        EnsureTenantContext();

        // Validate required fields
        if (!input.StationId.HasValue)
            throw new UserFriendlyException("Station is required.");
        if (!input.ChargerId.HasValue)
            throw new UserFriendlyException("Charger is required.");
        if (string.IsNullOrWhiteSpace(input.TransactionId))
            throw new UserFriendlyException("Transaction ID is required.");
        if (input.StartTime == default)
            throw new UserFriendlyException("Start time is required.");

        // Validate existence and tenant access
        var station = await _stationRepository.GetAsync(input.StationId.Value);
        EnsureTenantScopedAccess(station);

        var charger = await _chargerRepository.GetAsync(input.ChargerId.Value);
        EnsureTenantScopedAccess(charger);

        // Map and set defaults using Mapperly
        var mapper = new FutsCreateUpdateChargingSessionDtoToChargingSessionMapper();
        var session = mapper.Map(input);

        session.TenantId = CurrentTenant.Id;
        session.SessionStatus = ChargingSessionStatus.Preparing;
        session.PaymentStatus = ChargingPaymentStatus.Pending;

        await _repository.InsertAsync(session, autoSave: true);

        var dtoMapper = new FutsChargingSessionToChargingSessionDtoMapper();
        return dtoMapper.Map(session);
    }

    [Authorize(FutsPermissions.Sessions.Edit)]
    public async Task<ChargingSessionDto> StopAsync(StopChargingSessionDto input)
    {
        var session = await _repository.GetAsync(input.Id);
        EnsureTenantScopedAccess(session);

        session.StopTime = input.StopTime;
        session.MeterStopWh = input.MeterStopWh;
        session.EnergyKwh = input.EnergyKwh;
        session.DurationSeconds = input.DurationSeconds;
        session.Cost = input.Cost;
        session.PaymentStatus = input.PaymentStatus;
        session.SessionStatus = input.SessionStatus;
        session.Remarks = input.Remarks;

        await _repository.UpdateAsync(session, autoSave: true);

        var dtoMapper = new FutsChargingSessionToChargingSessionDtoMapper();
        return dtoMapper.Map(session);
    }

    [Authorize(FutsPermissions.Sessions.Edit)]
    public async Task<ChargingSessionDto> UpdateAsync(Guid id, CreateUpdateChargingSessionDto input)
    {
        var session = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(session);

        // Validate existence of Station/Charger if changed
        if (session.StationId != input.StationId && input.StationId.HasValue)
        {
            var station = await _stationRepository.GetAsync(input.StationId.Value);
            EnsureTenantScopedAccess(station);
        }
        if (session.ChargerId != input.ChargerId && input.ChargerId.HasValue)
        {
            var charger = await _chargerRepository.GetAsync(input.ChargerId.Value);
            EnsureTenantScopedAccess(charger);
        }

        var mapper = new FutsCreateUpdateChargingSessionDtoToChargingSessionMapper();
        mapper.Map(input, session);

        await _repository.UpdateAsync(session, autoSave: true);

        var dtoMapper = new FutsChargingSessionToChargingSessionDtoMapper();
        return dtoMapper.Map(session);
    }

    [Authorize(FutsPermissions.Sessions.Default)]
    public async Task<PagedResultDto<ChargingSessionDto>> GetListAsync(GetChargingSessionListDto input)
    {
        var queryable = await _repository.GetQueryableAsync();

        // Apply status filter if provided
        if (input.StatusFilter.HasValue)
        {
            queryable = queryable.Where(x => x.SessionStatus == input.StatusFilter.Value);
        }

        queryable = queryable.OrderBy(x => x.StartTime);
        var totalCount = await AsyncExecuter.CountAsync(queryable);
        var items = await AsyncExecuter.ToListAsync(queryable.Skip(input.SkipCount).Take(input.MaxResultCount));

        var dtoMapper = new FutsChargingSessionToChargingSessionDtoMapper();

        return new PagedResultDto<ChargingSessionDto>(
            totalCount,
            items.Select(x => dtoMapper.Map(x)).ToList()
        );
    }

    [Authorize(FutsPermissions.Sessions.Edit)]
    public async Task ApplyMeterAsync(Guid chargerId, int connectorId, long meterWh, DateTime meterTimestamp)
    {
        var queryable = await _repository.GetQueryableAsync();
        var session = await AsyncExecuter.FirstOrDefaultAsync(
            queryable.Where(x => x.ChargerId == chargerId && x.ConnectorId == connectorId && x.StopTime == null)
        );
        if (session == null)
            throw new UserFriendlyException("No active session found for this charger/connector.");

        session.MeterStopWh = meterWh;
        await _repository.UpdateAsync(session, autoSave: true);
    }

    [Authorize(FutsPermissions.Sessions.Default)]
    public async Task<ChargingSessionDto> GetAsync(Guid id)
    {
        var session = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(session);

        var dtoMapper = new FutsChargingSessionToChargingSessionDtoMapper();
        return dtoMapper.Map(session);
    }

    [Authorize(FutsPermissions.Sessions.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var session = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(session);
        await _repository.DeleteAsync(session, autoSave: true);
    }

    private void EnsureTenantScopedAccess(ChargingSession session)
    {
        var tenantId = EnsureTenantContext();
        if (session.TenantId != tenantId)
            throw new AbpAuthorizationException("Charging Session is tenant scoped.");
    }
    private void EnsureTenantScopedAccess(Station station)
    {
        var tenantId = EnsureTenantContext();
        if (station.TenantId != tenantId)
            throw new AbpAuthorizationException("Station is tenant scoped.");
    }
    private void EnsureTenantScopedAccess(Charger charger)
    {
        var tenantId = EnsureTenantContext();
        if (charger.TenantId != tenantId)
            throw new AbpAuthorizationException("Charger is tenant scoped.");
    }
    private Guid EnsureTenantContext()
    {
        if (!CurrentTenant.Id.HasValue)
            throw new AbpAuthorizationException("Charging Sessions are tenant scoped.");
        return CurrentTenant.Id.Value;
    }
}