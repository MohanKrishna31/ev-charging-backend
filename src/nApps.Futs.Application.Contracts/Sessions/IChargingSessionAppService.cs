using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace nApps.Futs.Sessions;

public interface IChargingSessionAppService
{
    Task<ChargingSessionDto> StartAsync(CreateUpdateChargingSessionDto input);
    Task<ChargingSessionDto> StopAsync(StopChargingSessionDto input);
    Task<ChargingSessionDto> UpdateAsync(Guid id, CreateUpdateChargingSessionDto input);
    Task<PagedResultDto<ChargingSessionDto>> GetListAsync(GetChargingSessionListDto input);
    Task ApplyMeterAsync(Guid chargerId, int connectorId, long meterWh, DateTime meterTimestamp);
    Task<ChargingSessionDto> GetAsync(Guid id);
    Task DeleteAsync(Guid id);
}