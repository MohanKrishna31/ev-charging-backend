using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace nApps.Futs.Pages;

[Collection(FutsTestConsts.CollectionDefinitionName)]
public class Index_Tests : FutsWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
