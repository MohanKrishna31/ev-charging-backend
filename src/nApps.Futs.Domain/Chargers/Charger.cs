using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using nApps.Futs.Stations;
using System.Collections.Generic;

namespace nApps.Futs.Chargers;

public class Charger : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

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

    public List<Connector> Connectors { get; set; } = new();

    public Charger()
    {
    }

    public Charger(Guid id, Guid stationId, string chargerCode, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        StationId = stationId;
        SetChargerCode(chargerCode);
        Status = ChargerStatus.Active;
    }

    public void SetChargerCode(string chargerCode)
    {
        var validatedValue = Check.NotNullOrWhiteSpace(chargerCode, nameof(chargerCode));
        if (validatedValue.Length > ChargerConsts.MaxChargerCodeLength)
        {
            throw new ArgumentException($"Charger code cannot be longer than {ChargerConsts.MaxChargerCodeLength} characters.", nameof(chargerCode));
        }

        ChargerCode = validatedValue;
    }

    public void SetSerialNumber(string? serialNumber)
    {
        if (serialNumber != null && serialNumber.Length > ChargerConsts.MaxSerialNumberLength)
        {
            throw new ArgumentException($"Serial number cannot be longer than {ChargerConsts.MaxSerialNumberLength} characters.", nameof(serialNumber));
        }

        SerialNumber = serialNumber;
    }

    public void SetModel(string? model)
    {
        if (model != null && model.Length > ChargerConsts.MaxModelLength)
        {
            throw new ArgumentException($"Model cannot be longer than {ChargerConsts.MaxModelLength} characters.", nameof(model));
        }

        Model = model;
    }

    public void SetManufacturer(string? manufacturer)
    {
        if (manufacturer != null && manufacturer.Length > ChargerConsts.MaxManufacturerLength)
        {
            throw new ArgumentException($"Manufacturer cannot be longer than {ChargerConsts.MaxManufacturerLength} characters.", nameof(manufacturer));
        }

        Manufacturer = manufacturer;
    }

    public void SetFirmware(string? firmware)
    {
        if (firmware != null && firmware.Length > ChargerConsts.MaxFirmwareLength)
        {
            throw new ArgumentException($"Firmware cannot be longer than {ChargerConsts.MaxFirmwareLength} characters.", nameof(firmware));
        }

        Firmware = firmware;
    }

    public void SetStationInfo(Station station)
    {
        StationId = station.Id;
        StationCode = station.StationCode;
        StationName = station.Name;
    }
}
