using nApps.Futs.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace nApps.Futs.Permissions;

public class FutsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(FutsPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(FutsPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(FutsPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(FutsPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(FutsPermissions.Books.Delete, L("Permission:Books.Delete"));

        var authorsPermission = myGroup.AddPermission(FutsPermissions.Authors.Default, L("Permission:Authors"));
        authorsPermission.AddChild(FutsPermissions.Authors.Create, L("Permission:Authors.Create"));
        authorsPermission.AddChild(FutsPermissions.Authors.Edit, L("Permission:Authors.Edit"));
        authorsPermission.AddChild(FutsPermissions.Authors.Delete, L("Permission:Authors.Delete"));

        myGroup.AddPermission(
            FutsPermissions.VendorProfile.Manage,
            L("Permission:VendorProfile.Manage"),
            multiTenancySide: MultiTenancySides.Tenant
        );

        var stationsPermission = myGroup.AddPermission(
            FutsPermissions.Stations.Default,
            L("Permission:Stations"),
            multiTenancySide: MultiTenancySides.Tenant
        );
        stationsPermission.AddChild(FutsPermissions.Stations.Create, L("Permission:Stations.Create"));
        stationsPermission.AddChild(FutsPermissions.Stations.Edit, L("Permission:Stations.Edit"));
        stationsPermission.AddChild(FutsPermissions.Stations.Delete, L("Permission:Stations.Delete"));

        var chargersPermission = myGroup.AddPermission(
            FutsPermissions.Chargers.Default,
            L("Permission:Chargers"),
            multiTenancySide: MultiTenancySides.Tenant
        );
        chargersPermission.AddChild(FutsPermissions.Chargers.Create, L("Permission:Chargers.Create"));
        chargersPermission.AddChild(FutsPermissions.Chargers.Edit, L("Permission:Chargers.Edit"));
        chargersPermission.AddChild(FutsPermissions.Chargers.Delete, L("Permission:Chargers.Delete"));

        var sessionsPermission = myGroup.AddPermission(
            FutsPermissions.Sessions.Default,
            L("Permission:Sessions"),
            multiTenancySide: MultiTenancySides.Tenant
        );
        sessionsPermission.AddChild(FutsPermissions.Sessions.Create, L("Permission:Sessions.Create"));
        sessionsPermission.AddChild(FutsPermissions.Sessions.Edit, L("Permission:Sessions.Edit"));
        sessionsPermission.AddChild(FutsPermissions.Sessions.Delete, L("Permission:Sessions.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(FutsPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<FutsResource>(name);
    }
}
