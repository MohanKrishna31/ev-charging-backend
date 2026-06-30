using Volo.Abp.Settings;

namespace nApps.Futs.Settings;

public class FutsSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(new SettingDefinition(FutsSettings.VendorProfileVendorCode, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileLegalName, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileDisplayName, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileBusinessType, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileRegistrationNumber, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileGSTNumber, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfilePANNumber, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileTaxIdentificationNumber, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileWebsite, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileEmail, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfilePhone, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileAlternatePhone, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfilePrimaryContactId, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileCountry, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileState, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileCity, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileLocation, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileLatitude, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileLongitude, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileTimezone, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileCurrency, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileAdditionalInfoJson, isVisibleToClients: true));
        context.Add(new SettingDefinition(FutsSettings.VendorProfileRemarks, isVisibleToClients: true));
    }
}
