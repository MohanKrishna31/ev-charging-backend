using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace nApps.Futs.Stations;

public class Station : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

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

    public List<StationImage> Images { get; set; } = new();

    public Station()
    {
    }

    public Station(Guid id, string stationCode, string name, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        SetStationCode(stationCode);
        SetName(name);
        Status = StationStatus.Active;
    }

    public void SetStationCode(string stationCode)
    {
        var validatedValue = Check.NotNullOrWhiteSpace(stationCode, nameof(stationCode));
        if (validatedValue.Length > StationConsts.MaxStationCodeLength)
        {
            throw new ArgumentException($"Station code cannot be longer than {StationConsts.MaxStationCodeLength} characters.", nameof(stationCode));
        }

        StationCode = validatedValue;
    }

    public void SetName(string name)
    {
        var validatedValue = Check.NotNullOrWhiteSpace(name, nameof(name));
        if (validatedValue.Length > StationConsts.MaxNameLength)
        {
            throw new ArgumentException($"Name cannot be longer than {StationConsts.MaxNameLength} characters.", nameof(name));
        }

        Name = validatedValue;
    }
}
