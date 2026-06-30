using nApps.Futs.MongoDB;
using nApps.Futs.Samples;
using Xunit;

namespace nApps.Futs.MongoDb.Applications;

[Collection(FutsTestConsts.CollectionDefinitionName)]
public class MongoDBSampleAppServiceTests : SampleAppServiceTests<FutsMongoDbTestModule>
{

}
