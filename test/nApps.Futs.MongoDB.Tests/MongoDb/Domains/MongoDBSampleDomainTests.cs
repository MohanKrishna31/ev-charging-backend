using nApps.Futs.Samples;
using Xunit;

namespace nApps.Futs.MongoDB.Domains;

[Collection(FutsTestConsts.CollectionDefinitionName)]
public class MongoDBSampleDomainTests : SampleDomainTests<FutsMongoDbTestModule>
{

}
