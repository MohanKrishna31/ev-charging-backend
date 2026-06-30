using System;
using Volo.Abp.Application.Dtos;

namespace nApps.Futs.Stations;

public class StationDto : FullAuditedEntityDto<Guid>
{
    public string StationCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Address { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public string? ContactInfo { get; set; }

    public string? BusinessHours { get; set; }

    public string? Facilities { get; set; }

    public string? OtherInfoJson { get; set; }

    public StationStatus Status { get; set; }

    public int ImageCount { get; set; }
}
