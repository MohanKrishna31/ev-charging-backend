using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.Stations;

public class CreateUpdateStationDto
{
    [Required]
    [StringLength(StationConsts.MaxStationCodeLength)]
    public string StationCode { get; set; } = string.Empty;

    [Required]
    [StringLength(StationConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [StringLength(StationConsts.MaxAddressLength)]
    public string? Address { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    [StringLength(StationConsts.MaxContactInfoLength)]
    public string? ContactInfo { get; set; }

    [StringLength(StationConsts.MaxBusinessHoursLength)]
    public string? BusinessHours { get; set; }

    [StringLength(StationConsts.MaxFacilitiesLength)]
    public string? Facilities { get; set; }

    [StringLength(StationConsts.MaxOtherInfoJsonLength)]
    public string? OtherInfoJson { get; set; }

    [Required]
    public StationStatus Status { get; set; } = StationStatus.Active;
}
