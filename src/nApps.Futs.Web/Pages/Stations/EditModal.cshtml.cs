using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nApps.Futs.Stations;
using Volo.Abp.Content;

namespace nApps.Futs.Web.Pages.Stations;

public class EditModalModel : FutsPageModel
{
    public class ExistingStationImageViewModel
    {
        public string BlobName { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public string PreviewDataUrl { get; set; } = string.Empty;
    }

    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateStationDto Station { get; set; } = new();

    [BindProperty]
    public List<IFormFile>? UploadedImages { get; set; } = new();

    [BindProperty]
    public List<string> RemovedImageBlobNames { get; set; } = new();

    public List<ExistingStationImageViewModel> ExistingImages { get; set; } = new();

    private readonly IStationAppService _stationAppService;

    public EditModalModel(IStationAppService stationAppService)
    {
        _stationAppService = stationAppService;
    }

    public async Task OnGetAsync()
    {
        var stationDto = await _stationAppService.GetAsync(Id);
        Station = ObjectMapper.Map<StationDto, CreateUpdateStationDto>(stationDto);

        var imageList = await _stationAppService.GetImagesAsync(Id);
        ExistingImages = await BuildExistingImagesAsync(imageList.Items.ToList());
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _stationAppService.UpdateAsync(Id, Station);

        foreach (var blobName in RemovedImageBlobNames.Distinct())
        {
            await _stationAppService.DeleteImageAsync(Id, blobName);
        }

        await UploadImagesAsync(Id);
        return NoContent();
    }

    private async Task UploadImagesAsync(Guid stationId)
    {
        foreach (var file in UploadedImages)
        {
            if (file.Length <= 0)
            {
                continue;
            }

            await using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);

            await _stationAppService.UploadImageAsync(stationId, new CreateStationImageDto
            {
                FileName = file.FileName,
                ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                ContentBase64 = Convert.ToBase64String(memoryStream.ToArray())
            });
        }
    }

    private async Task<List<ExistingStationImageViewModel>> BuildExistingImagesAsync(List<StationImageDto> images)
    {
        var result = new List<ExistingStationImageViewModel>();

        foreach (var image in images)
        {
            var previewDataUrl = string.Empty;

            try
            {
                var imageFile = await _stationAppService.GetImageFileAsync(Id, image.BlobName);
                await using var stream = imageFile.GetStream();
                await using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);

                var contentType = string.IsNullOrWhiteSpace(image.ContentType)
                    ? "image/png"
                    : image.ContentType;

                previewDataUrl = $"data:{contentType};base64,{Convert.ToBase64String(memoryStream.ToArray())}";
            }
            catch
            {
                // Skip preview generation for corrupted or missing blobs while still showing metadata.
            }

            result.Add(new ExistingStationImageViewModel
            {
                BlobName = image.BlobName,
                FileName = image.FileName,
                ContentType = image.ContentType,
                PreviewDataUrl = previewDataUrl
            });
        }

        return result;
    }
}
