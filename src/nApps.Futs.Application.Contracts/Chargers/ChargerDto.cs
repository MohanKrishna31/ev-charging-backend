using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace nApps.Futs.Chargers;

public class ChargerDto : FullAuditedEntityDto<Guid>
{
    public Guid StationId { get; set; }

    public string StationCode { get; set; } = string.Empty;

    public string StationName { get; set; } = string.Empty;

    public string ChargerCode { get; set; } = string.Empty;

    public string? SerialNumber { get; set; }

    public string? Model { get; set; }

    public string? Manufacturer { get; set; }

    public string? Firmware { get; set; }

    public ChargerProtocol Protocol { get; set; }

    public ChargerNetwork Network { get; set; }

    public ChargerStatus Status { get; set; }

    public string? OtherInfoJson { get; set; }

    public List<ConnectorDto> Connectors { get; set; } = new();
}
