using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nApps.Futs.Stations;

namespace nApps.Futs.Web.Pages.Stations;

public class CreateModalModel : FutsPageModel
{
    [BindProperty]
    public CreateUpdateStationDto Station { get; set; } = new();

    [BindProperty]
    public List<IFormFile> UploadedImages { get; set; } = new();

    private readonly IStationAppService _stationAppService;

    public CreateModalModel(IStationAppService stationAppService)
    {
        _stationAppService = stationAppService;
    }

    public void OnGet()
    {
        Station = new CreateUpdateStationDto
        {
            Status = StationStatus.Active
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var station = await _stationAppService.CreateAsync(Station);
        await UploadImagesAsync(station.Id);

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
}
