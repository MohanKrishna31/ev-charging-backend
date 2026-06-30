using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace nApps.Futs.Stations;

public interface IStationAppService :
    ICrudAppService<
        StationDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateStationDto>
{
    Task<ListResultDto<StationImageDto>> GetImagesAsync(Guid id);

    Task<StationImageDto> UploadImageAsync(Guid id, CreateStationImageDto input);

    Task DeleteImageAsync(Guid id, string blobName);

    Task<IRemoteStreamContent> GetImageFileAsync(Guid id, string blobName);
}
