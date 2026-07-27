using Localization.Resources.AbpUi;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using nApps.Futs.Hubs;
using nApps.Futs.Localization;
using nApps.Futs.Notifications;
using Volo.Abp.Account;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;

namespace nApps.Futs;

[DependsOn(
   typeof(FutsApplicationContractsModule),
   typeof(AbpPermissionManagementHttpApiModule),
   typeof(AbpSettingManagementHttpApiModule),
   typeof(AbpAccountHttpApiModule),
   typeof(AbpIdentityHttpApiModule),
   typeof(AbpTenantManagementHttpApiModule),
   typeof(AbpFeatureManagementHttpApiModule)
   )]
public class FutsHttpApiModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureLocalization();

        context.Services.AddSignalR();

        context.Services.AddSingleton<IUserIdProvider, SubClaimUserIdProvider>();

        context.Services.AddTransient<INotificationPublisher, SignalRNotificationManager>();
    }

    private void ConfigureLocalization()
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources.Get<FutsResource>().AddBaseTypes(typeof(AbpUiResource));
        });
    }
}