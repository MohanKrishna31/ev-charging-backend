using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Application.Dtos;
using nApps.Futs.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Threading;

namespace nApps.Futs.Sessions;

[Authorize(FutsPermissions.Sessions.Default)]
public class ChargingSessionAppService : ApplicationService, IChargingSessionAppService
{
    private readonly IRepository<ChargingSession, Guid> _repository;

    public ChargingSessionAppService(IRepository<ChargingSession, Guid> repository)
    {
        _repository = repository;
    }

    public virtual async Task<ChargingSessionDto> GetAsync(Guid id)
    {
        var entity = await _repository.GetAsync(id);
        return ObjectMapper.Map<ChargingSession, ChargingSessionDto>(entity);
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    public virtual async Task<ChargingSessionDto> StartAsync(CreateChargingSessionDto input)
    {
        var entity = ObjectMapper.Map<CreateChargingSessionDto, ChargingSession>(input);
        // initialize server fields
        entity.StartTime = DateTime.UtcNow;
        entity.SessionStatus = ChargingSessionStatus.Preparing;

        await _repository.InsertAsync(entity);
        return ObjectMapper.Map<ChargingSession, ChargingSessionDto>(entity);
    }

    public virtual async Task<ChargingSessionDto> StopAsync(StopChargingSessionDto input)
    {
        var entity = await _repository.GetAsync(input.Id);
        entity.StopTime = input.StopTime.ToUniversalTime();
        entity.MeterStopWh = input.MeterStopWh;
        entity.DurationSeconds = (int)(entity.StopTime.Value - entity.StartTime).TotalSeconds;
        entity.EnergyKwh = Math.Round((decimal)((entity.MeterStopWh - entity.MeterStartWh) / 1000.0M), 3);
        entity.SessionStatus = ChargingSessionStatus.Completed;

        await _repository.UpdateAsync(entity);
        return ObjectMapper.Map<ChargingSession, ChargingSessionDto>(entity);
    }

    public virtual async Task<PagedResultDto<ChargingSessionDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var query = await _repository.GetQueryableAsync();
        var list = query.OrderByDescending(x => x.StartTime);

        var total = list.Count();
        var items = list.Skip(input.SkipCount).Take(input.MaxResultCount).ToList();

        return new PagedResultDto<ChargingSessionDto>(total, ObjectMapper.Map<List<ChargingSession>, List<ChargingSessionDto>>(items));
    }

    public virtual async Task ApplyMeterAsync(Guid chargerId, int connectorId, long meterWh, DateTime meterTimestamp)
    {
        // find active session for charger+connector
        var query = await _repository.GetQueryableAsync();
        var session = query.FirstOrDefault(s => s.ChargerId == chargerId && s.ConnectorId == connectorId && s.SessionStatus == ChargingSessionStatus.Charging);
        if (session == null) return;

        session.MeterStopWh = meterWh;
        session.DurationSeconds = (int)(DateTime.UtcNow - session.StartTime).TotalSeconds;
        session.EnergyKwh = Math.Round((decimal)((session.MeterStopWh.GetValueOrDefault() - session.MeterStartWh) / 1000.0M), 3);
        await _repository.UpdateAsync(session);
    }
}
