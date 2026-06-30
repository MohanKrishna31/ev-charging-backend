using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.Stations;

public class CreateStationImageDto
{
    [Required]
    [StringLength(StationConsts.MaxImageFileNameLength)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [StringLength(StationConsts.MaxImageContentTypeLength)]
    public string ContentType { get; set; } = string.Empty;

    [Required]
    public string ContentBase64 { get; set; } = string.Empty;
}
