using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace nApps.Futs.VendorProfiles;

public interface IVendorProfileAppService : IApplicationService
{
    Task<VendorProfileDto> GetAsync();

    Task UpdateAsync(VendorProfileDto input);
}
