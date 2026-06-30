using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using nApps.Futs.Authors;
using nApps.Futs.Books;
using nApps.Futs.Stations;
namespace nApps.Futs.Web;
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsWebMappers : MapperBase<BookDto, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(BookDto source);
    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
}
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsAuthorDtoToCreateUpdateAuthorDtoMapper : MapperBase<AuthorDto, CreateUpdateAuthorDto>
{
    public override partial CreateUpdateAuthorDto Map(AuthorDto source);
    public override partial void Map(AuthorDto source, CreateUpdateAuthorDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class FutsStationDtoToCreateUpdateStationDtoMapper : MapperBase<StationDto, CreateUpdateStationDto>
{
    public override partial CreateUpdateStationDto Map(StationDto source);
    public override partial void Map(StationDto source, CreateUpdateStationDto destination);
}
