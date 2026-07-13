using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using nApps.Futs.Sessions;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace nApps.Futs.Web.Pages.Sessions
{
    public class IndexModel : AbpPageModel
    {
        private readonly IChargingSessionAppService _sessionAppService;

        public IndexModel(IChargingSessionAppService sessionAppService)
        {
            _sessionAppService = sessionAppService;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnGetListAsync([FromQuery] Volo.Abp.Application.Dtos.PagedAndSortedResultRequestDto input)
        {
            var result = await _sessionAppService.GetListAsync(input);
            return new JsonResult(result);
        }
    }
}
