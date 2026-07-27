using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using nApps.Futs.Authors;
using nApps.Futs.Books;
using nApps.Futs.Chargers;
using nApps.Futs.Customers;
using nApps.Futs.Stations;
using nApps.Futs.Sessions;

namespace nApps.Futs;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsBookToBookDtoMapper : MapperBase<Book, BookDto>
{
    [MapperIgnoreTarget(nameof(BookDto.AuthorName))]
    public override partial BookDto Map(Book source);

    [MapperIgnoreTarget(nameof(BookDto.AuthorName))]
    public override partial void Map(Book source, BookDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCreateUpdateBookDtoToBookMapper : MapperBase<CreateUpdateBookDto, Book>
{
    public override partial Book Map(CreateUpdateBookDto source);

    public override partial void Map(CreateUpdateBookDto source, Book destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsAuthorToAuthorDtoMapper : MapperBase<Author, AuthorDto>
{
    public override partial AuthorDto Map(Author source);

    public override partial void Map(Author source, AuthorDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCreateUpdateAuthorDtoToAuthorMapper : MapperBase<CreateUpdateAuthorDto, Author>
{
    public override partial Author Map(CreateUpdateAuthorDto source);

    public override partial void Map(CreateUpdateAuthorDto source, Author destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsAuthorToAuthorExcelDtoMapper : MapperBase<Author, AuthorExcelDto>
{
    public override partial AuthorExcelDto Map(Author source);

    public override partial void Map(Author source, AuthorExcelDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsStationToStationDtoMapper : MapperBase<Station, StationDto>
{
    [MapperIgnoreTarget(nameof(StationDto.ImageCount))]
    public override partial StationDto Map(Station source);

    [MapperIgnoreTarget(nameof(StationDto.ImageCount))]
    public override partial void Map(Station source, StationDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCreateUpdateStationDtoToStationMapper : MapperBase<CreateUpdateStationDto, Station>
{
    [MapperIgnoreTarget(nameof(Station.Images))]
    [MapperIgnoreTarget(nameof(Station.TenantId))]
    public override partial Station Map(CreateUpdateStationDto source);

    [MapperIgnoreTarget(nameof(Station.Images))]
    [MapperIgnoreTarget(nameof(Station.TenantId))]
    public override partial void Map(CreateUpdateStationDto source, Station destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsChargerToChargerDtoMapper : MapperBase<Charger, ChargerDto>
{
    public override partial ChargerDto Map(Charger source);

    public override partial void Map(Charger source, ChargerDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCreateUpdateChargerDtoToChargerMapper : MapperBase<CreateUpdateChargerDto, Charger>
{
    [MapperIgnoreTarget(nameof(Charger.StationCode))]
    [MapperIgnoreTarget(nameof(Charger.StationName))]
    [MapperIgnoreTarget(nameof(Charger.TenantId))]
    public override partial Charger Map(CreateUpdateChargerDto source);

    [MapperIgnoreTarget(nameof(Charger.StationCode))]
    [MapperIgnoreTarget(nameof(Charger.StationName))]
    [MapperIgnoreTarget(nameof(Charger.TenantId))]
    public override partial void Map(CreateUpdateChargerDto source, Charger destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsConnectorToConnectorDtoMapper : MapperBase<Connector, ConnectorDto>
{
    public override partial ConnectorDto Map(Connector source);

    public override partial void Map(Connector source, ConnectorDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCreateUpdateConnectorDtoToConnectorMapper : MapperBase<CreateUpdateConnectorDto, Connector>
{
    // The Connector DTO contains last meter fields but domain Connector uses different names (LastMeterEnergyWh etc.)
    // Ensure mapper ignores mapping of meter snapshot fields when creating/updating connectors from DTOs.
    // The ConnectorDto includes last meter snapshot fields named LastMeterEnergyWh, LastMeterPowerW, LastMeterCurrentA,
    // LastMeterVoltageV and LastMeterTimestamp. Ensure mapper ignores these when mapping CreateUpdateConnectorDto -> Connector
    // if the domain Connector does not expose same exact members.
    [MapperIgnoreTarget("LastMeterEnergyWh")]
    [MapperIgnoreTarget("LastMeterPowerW")]
    [MapperIgnoreTarget("LastMeterCurrentA")]
    [MapperIgnoreTarget("LastMeterVoltageV")]
    [MapperIgnoreTarget("LastMeterTimestamp")]
    public override partial Connector Map(CreateUpdateConnectorDto source);

    [MapperIgnoreTarget("LastMeterEnergyWh")]
    [MapperIgnoreTarget("LastMeterPowerW")]
    [MapperIgnoreTarget("LastMeterCurrentA")]
    [MapperIgnoreTarget("LastMeterVoltageV")]
    [MapperIgnoreTarget("LastMeterTimestamp")]
    public override partial void Map(CreateUpdateConnectorDto source, Connector destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsStationImageToStationImageDtoMapper : MapperBase<StationImage, StationImageDto>
{
    public override partial StationImageDto Map(StationImage source);

    public override partial void Map(StationImage source, StationImageDto destination);
}

// ======================== SESSION MAPPERS (UPDATED) ========================

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsChargingSessionToChargingSessionDtoMapper : MapperBase<ChargingSession, ChargingSessionDto>
{
    public override partial ChargingSessionDto Map(ChargingSession source);
    public override partial void Map(ChargingSession source, ChargingSessionDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCreateUpdateChargingSessionDtoToChargingSessionMapper : MapperBase<CreateUpdateChargingSessionDto, ChargingSession>
{
    // Ignore TenantId because it is set by ABP's multi-tenancy infrastructure.
    // Navigation properties (Charger, Connector, etc.) are set via foreign keys (ChargerId, ConnectorId, etc.),
    // so we don't need to ignore them – they will be mapped automatically.
    [MapperIgnoreTarget(nameof(ChargingSession.TenantId))]
    public override partial ChargingSession Map(CreateUpdateChargingSessionDto source);
    [MapperIgnoreTarget(nameof(ChargingSession.TenantId))]
    public override partial void Map(CreateUpdateChargingSessionDto source, ChargingSession destination);
}

// ======================== CUSTOMER MAPPERS ========================

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCustomerToCustomerDtoMapper : MapperBase<Customer, CustomerDto>
{
    public override partial CustomerDto Map(Customer source);

    public override partial void Map(Customer source, CustomerDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsCustomerToCustomerProfileDtoMapper : MapperBase<Customer, CustomerProfileDto>
{
    public override partial CustomerProfileDto Map(Customer source);

    public override partial void Map(Customer source, CustomerProfileDto destination);
}