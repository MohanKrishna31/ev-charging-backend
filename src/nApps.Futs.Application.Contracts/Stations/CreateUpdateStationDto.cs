using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.Stations;

public class CreateUpdateStationDto
{
    [Required(ErrorMessage = "Station Code is required")]
    [StringLength(StationConsts.MaxStationCodeLength, ErrorMessage = "Station Code cannot exceed {1} characters")]
    public string StationCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Station Name is required")]
    [StringLength(StationConsts.MaxNameLength, ErrorMessage = "Station Name cannot exceed {1} characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(StationConsts.MaxAddressLength, ErrorMessage = "Address cannot exceed {1} characters")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Latitude is required")]
    public double? Latitude { get; set; }

    [Required(ErrorMessage = "Longitude is required")]
    public double? Longitude { get; set; }

    [Required(ErrorMessage = "Contact Info is required")]
    [StringLength(StationConsts.MaxContactInfoLength, ErrorMessage = "Contact Info cannot exceed {1} characters")]
    public string? ContactInfo { get; set; }

    [Required(ErrorMessage = "Business Hours are required")]
    [StringLength(StationConsts.MaxBusinessHoursLength, ErrorMessage = "Business Hours cannot exceed {1} characters")]
    public string? BusinessHours { get; set; }

    [Required(ErrorMessage = "Facilities are required")]
    [StringLength(StationConsts.MaxFacilitiesLength, ErrorMessage = "Facilities cannot exceed {1} characters")]
    public string? Facilities { get; set; }

    [Required(ErrorMessage = "Other Info is required")]
    [StringLength(StationConsts.MaxOtherInfoJsonLength, ErrorMessage = "Other Info cannot exceed {1} characters")]
    public string? OtherInfoJson { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public StationStatus Status { get; set; } = StationStatus.Active;
}