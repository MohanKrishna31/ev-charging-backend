using System.Threading.Tasks;
using nApps.Futs.Localization;
using nApps.Futs.Permissions;
using nApps.Futs.MultiTenancy;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.Abp.TenantManagement.Web.Navigation;
namespace nApps.Futs.Web.Menus;
public class FutsMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }
    private static Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<FutsResource>();
        //Home
        context.Menu.AddItem(
            new ApplicationMenuItem(
                FutsMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fa fa-home",
                order: 1
            )
        );

      
        context.Menu.AddItem(
            new ApplicationMenuItem(
                FutsMenus.StationManagement,
                l["Menu:Stations"],
                "~/Stations",
                icon: "fa fa-charging-station",
                order: 2
            ).RequirePermissions(FutsPermissions.Stations.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                FutsMenus.ChargerManagement,
                l["Menu:Chargers"],
                "~/Chargers",
                icon: "fa fa-bolt",
                order: 3
            ).RequirePermissions(FutsPermissions.Chargers.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                FutsMenus.SessionManagement,
                l["Menu:Sessions"],
                "~/Sessions",
                icon: "fa fa-history",
                order: 4
                ).RequirePermissions(FutsPermissions.Sessions.Default)
        );

        context.Menu.AddItem(
          new ApplicationMenuItem(
              FutsMenus.VendorProfile,
              l["Menu:VendorProfile"],
              "~/VendorProfile",
              icon: "fa fa-building",
              order: 5
          ).RequirePermissions(FutsPermissions.VendorProfile.Manage)
      );


        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 6;
        //Administration->Identity
        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 1);

        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }

        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 3);
        //Administration->Settings
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 8);

        return Task.CompletedTask;
    }
}
