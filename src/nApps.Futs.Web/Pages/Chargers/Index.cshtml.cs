using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using nApps.Futs.Permissions;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace nApps.Futs.Web.Pages.Chargers;

[Authorize(FutsPermissions.Chargers.Default)]
public class IndexModel : AbpPageModel
{
}
