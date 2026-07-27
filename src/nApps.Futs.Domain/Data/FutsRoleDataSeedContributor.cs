using Microsoft.AspNetCore.Identity;
using nApps.Futs.Authorization;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.Domain.Services;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace nApps.Futs.Data;

public class FutsRoleDataSeedContributor : DomainService, IDataSeedContributor
{
    private readonly IdentityRoleManager _roleManager;
    private readonly ICurrentTenant _currentTenant;

    public FutsRoleDataSeedContributor(IdentityRoleManager roleManager,ICurrentTenant currentTenant)
    {
        _roleManager = roleManager;
        _currentTenant = currentTenant;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        if (_currentTenant.IsAvailable)
        {
            // Tenant Roles
            await CreateRoleIfNotExistsAsync(FutsRoles.Owner);
            await CreateRoleIfNotExistsAsync(FutsRoles.Manager);
            await CreateRoleIfNotExistsAsync(FutsRoles.Operator);
            await CreateRoleIfNotExistsAsync(FutsRoles.Technician);
        }
        else
        {
            // Host Roles
            await CreateRoleIfNotExistsAsync(FutsRoles.Customer);
            await CreateRoleIfNotExistsAsync(FutsRoles.Support);
        }
    }

    private async Task CreateRoleIfNotExistsAsync(string roleName)
    {
        var role = await _roleManager.FindByNameAsync(roleName);

        if (role != null)
        {
            return;
        }

        var identityRole = new IdentityRole(GuidGenerator.Create(),roleName,_currentTenant.Id);

        (await _roleManager.CreateAsync(identityRole)).CheckErrors();
    }
}