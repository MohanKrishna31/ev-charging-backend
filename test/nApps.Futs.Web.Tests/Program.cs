using Microsoft.AspNetCore.Builder;
using nApps.Futs;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("nApps.Futs.Web.csproj"); 
await builder.RunAbpModuleAsync<FutsWebTestModule>(applicationName: "nApps.Futs.Web");

public partial class Program
{
}
