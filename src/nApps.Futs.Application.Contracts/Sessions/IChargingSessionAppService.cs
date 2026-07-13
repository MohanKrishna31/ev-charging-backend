using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace nApps.Futs.Sessions;

public interface IChargingSessionAppService
{
    Task<ChargingSessionDto> StartAsync(CreateChargingSessionDto input);

    Task<ChargingSessionDto> StopAsync(StopChargingSessionDto input);

    Task<PagedResultDto<ChargingSessionDto>> GetListAsync(PagedAndSortedResultRequestDto input);

    Task ApplyMeterAsync(Guid chargerId, int connectorId, long meterWh, DateTime meterTimestamp);

    Task<ChargingSessionDto> GetAsync(Guid id);

    Task DeleteAsync(Guid id);
}
