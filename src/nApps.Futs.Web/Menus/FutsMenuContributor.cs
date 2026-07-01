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
                FutsMenus.VendorProfile,
                l["Menu:VendorProfile"],
                "~/VendorProfile",
                icon: "fa fa-building",
                order: 2
            ).RequirePermissions(FutsPermissions.VendorProfile.Manage)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                FutsMenus.StationManagement,
                l["Menu:Stations"],
                "~/Stations",
                icon: "fa fa-charging-station",
                order: 3
            ).RequirePermissions(FutsPermissions.Stations.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                FutsMenus.ChargerManagement,
                l["Menu:Chargers"],
                "~/Chargers",
                icon: "fa fa-bolt",
                order: 4
            ).RequirePermissions(FutsPermissions.Chargers.Default)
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

        context.Menu.AddItem(
            new ApplicationMenuItem(
                "BooksStore",
                l["Menu:Futs"],
                icon: "fa fa-book"
            ).AddItem(
                new ApplicationMenuItem(
                    "BooksStore.Books",
                    l["Menu:Books"],
                    url: "/Books"
                ).RequirePermissions(FutsPermissions.Books.Default)
            ).AddItem(
                new ApplicationMenuItem(
                    "BooksStore.Authors",
                    l["Menu:Authors"],
                    url: "/Authors"
                ).RequirePermissions(FutsPermissions.Authors.Default)
            ).AddItem(
                new ApplicationMenuItem(
                    FutsMenus.StationManagement,
                    l["Menu:Stations"],
                    url: "/Stations"
                ).RequirePermissions(FutsPermissions.Stations.Default)
            )
        );

        return Task.CompletedTask;
    }
}
