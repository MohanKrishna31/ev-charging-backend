using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace nApps.Futs.Chargers;

public interface IChargerAppService :
    ICrudAppService<
        ChargerDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateChargerDto>
{
    Task<ListResultDto<ChargerDto>> GetByStationAsync(Guid stationId);
}
