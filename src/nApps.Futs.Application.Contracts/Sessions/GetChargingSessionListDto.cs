using Volo.Abp.Application.Dtos;

namespace nApps.Futs.Sessions;

public class GetChargingSessionListDto : PagedAndSortedResultRequestDto
{
    public ChargingSessionStatus? StatusFilter { get; set; }
}