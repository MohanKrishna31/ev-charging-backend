using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using nApps.Futs.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Authorization;
using Volo.Abp.BlobStoring;
using Volo.Abp.Content;
using Volo.Abp.Domain.Repositories;
using System.Linq.Dynamic.Core;

namespace nApps.Futs.Stations;

[Authorize(FutsPermissions.Stations.Default)]
public class StationAppService : FutsAppService, IStationAppService
{
    private readonly IRepository<Station, Guid> _repository;
    private readonly IBlobContainer<StationImageContainer> _blobContainer;

    public StationAppService(
        IRepository<Station, Guid> repository,
        IBlobContainer<StationImageContainer> blobContainer)
    {
        _repository = repository;
        _blobContainer = blobContainer;
    }

    public async Task<StationDto> GetAsync(Guid id)
    {
        var station = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(station);
        return MapToStationDto(station);
    }

    public async Task<PagedResultDto<StationDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var queryable = await _repository.GetQueryableAsync();
        var query = queryable
            .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? nameof(Station.Name) : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var stations = await AsyncExecuter.ToListAsync(query);
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        return new PagedResultDto<StationDto>(
            totalCount,
            stations.Select(MapToStationDto).ToList()
        );
    }

    [Authorize(FutsPermissions.Stations.Create)]
    public async Task<StationDto> CreateAsync(CreateUpdateStationDto input)
    {
        EnsureTenantContext();

        var mapper = new FutsCreateUpdateStationDtoToStationMapper();
        var station = mapper.Map(input);

        station.TenantId = CurrentTenant.Id;

        await _repository.InsertAsync(station, autoSave: true);
        return MapToStationDto(station);
    }

    [Authorize(FutsPermissions.Stations.Edit)]
    public async Task<StationDto> UpdateAsync(Guid id, CreateUpdateStationDto input)
    {
        var station = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(station);

        var mapper = new FutsCreateUpdateStationDtoToStationMapper();
        mapper.Map(input, station);

        await _repository.UpdateAsync(station, autoSave: true);

        return MapToStationDto(station);
    }

    [Authorize(FutsPermissions.Stations.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var station = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(station);

        foreach (var image in station.Images)
        {
            await _blobContainer.DeleteAsync(image.BlobName);
        }

        await _repository.DeleteAsync(station, autoSave: true);
    }

    public async Task<ListResultDto<StationImageDto>> GetImagesAsync(Guid id)
    {
        var station = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(station);

        var mapper = new FutsStationImageToStationImageDtoMapper();

        return new ListResultDto<StationImageDto>(
            station.Images.Select(image => mapper.Map(image)).ToList()
        );
    }

    [Authorize(FutsPermissions.Stations.Edit)]
    public async Task<StationImageDto> UploadImageAsync(Guid id, CreateStationImageDto input)
    {
        var station = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(station);

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(input.ContentBase64);
        }
        catch (FormatException)
        {
            throw new UserFriendlyException(L["InvalidImageContent"]);
        }

        var blobName = BuildBlobName(id, input.FileName);
        await _blobContainer.SaveAsync(blobName, bytes, overrideExisting: false);

        var image = new StationImage(blobName, input.FileName, input.ContentType);
        station.Images.Add(image);
        await _repository.UpdateAsync(station, autoSave: true);

        var mapper = new FutsStationImageToStationImageDtoMapper();
        return mapper.Map(image);
    }

    [Authorize(FutsPermissions.Stations.Edit)]
    public async Task DeleteImageAsync(Guid id, string blobName)
    {
        var station = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(station);

        var image = station.Images.FirstOrDefault(x => x.BlobName == blobName);
        if (image == null)
        {
            return;
        }

        station.Images.Remove(image);
        await _repository.UpdateAsync(station, autoSave: true);
        await _blobContainer.DeleteAsync(blobName);
    }

    public async Task<IRemoteStreamContent> GetImageFileAsync(Guid id, string blobName)
    {
        var station = await _repository.GetAsync(id);
        EnsureTenantScopedAccess(station);

        var image = station.Images.FirstOrDefault(x => x.BlobName == blobName);
        if (image == null)
        {
            throw new UserFriendlyException(L["ImageNotFound"]);
        }

        var bytes = await _blobContainer.GetAllBytesAsync(blobName);
        var stream = new MemoryStream(bytes);

        return new RemoteStreamContent(
            stream,
            image.FileName,
            string.IsNullOrWhiteSpace(image.ContentType) ? "application/octet-stream" : image.ContentType
        );
    }

    private StationDto MapToStationDto(Station station)
    {
        var mapper = new FutsStationToStationDtoMapper();
        var dto = mapper.Map(station);

        dto.ImageCount = station.Images.Count;
        return dto;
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
            throw new AbpAuthorizationException("Stations are tenant scoped and not available for host context.");
        }

        return CurrentTenant.Id.Value;
    }

    private string BuildBlobName(Guid stationId, string fileName)
    {
        var tenantId = CurrentTenant.Id?.ToString("N") ?? "host";
        var safeFileName = string.Join("-", fileName.Split(System.IO.Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        return $"{tenantId}/{stationId:N}/{GuidGenerator.Create():N}-{safeFileName}";
    }
}