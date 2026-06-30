using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using nApps.Futs.Permissions;
using nApps.Futs.Settings;
using Volo.Abp.Authorization;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace nApps.Futs.VendorProfiles;

[Authorize(FutsPermissions.VendorProfile.Manage)]
public class VendorProfileAppService : FutsAppService, IVendorProfileAppService
{
    private readonly ISettingProvider _settingProvider;
    private readonly ISettingManager _settingManager;

    public VendorProfileAppService(ISettingProvider settingProvider, ISettingManager settingManager)
    {
        _settingProvider = settingProvider;
        _settingManager = settingManager;
    }

    public async Task<VendorProfileDto> GetAsync()
    {
        EnsureTenantContext();

        return new VendorProfileDto
        {
            VendorCode = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileVendorCode),
            LegalName = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileLegalName),
            DisplayName = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileDisplayName),
            BusinessType = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileBusinessType),
            RegistrationNumber = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileRegistrationNumber),
            GSTNumber = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileGSTNumber),
            PANNumber = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfilePANNumber),
            TaxIdentificationNumber = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileTaxIdentificationNumber),
            Website = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileWebsite),
            Email = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileEmail),
            Phone = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfilePhone),
            AlternatePhone = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileAlternatePhone),
            PrimaryContactId = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfilePrimaryContactId),
            Country = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileCountry),
            State = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileState),
            City = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileCity),
            Location = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileLocation),
            Latitude = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileLatitude),
            Longitude = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileLongitude),
            Timezone = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileTimezone),
            Currency = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileCurrency),
            AdditionalInfoJson = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileAdditionalInfoJson),
            Remarks = await _settingProvider.GetOrNullAsync(FutsSettings.VendorProfileRemarks)
        };
    }

    public async Task UpdateAsync(VendorProfileDto input)
    {
        var tenantId = EnsureTenantContext();

        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileVendorCode, input.VendorCode);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileLegalName, input.LegalName);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileDisplayName, input.DisplayName);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileBusinessType, input.BusinessType);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileRegistrationNumber, input.RegistrationNumber);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileGSTNumber, input.GSTNumber);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfilePANNumber, input.PANNumber);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileTaxIdentificationNumber, input.TaxIdentificationNumber);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileWebsite, input.Website);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileEmail, input.Email);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfilePhone, input.Phone);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileAlternatePhone, input.AlternatePhone);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfilePrimaryContactId, input.PrimaryContactId);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileCountry, input.Country);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileState, input.State);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileCity, input.City);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileLocation, input.Location);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileLatitude, input.Latitude);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileLongitude, input.Longitude);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileTimezone, input.Timezone);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileCurrency, input.Currency);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileAdditionalInfoJson, input.AdditionalInfoJson);
        await _settingManager.SetForTenantAsync(tenantId, FutsSettings.VendorProfileRemarks, input.Remarks);
    }

    private Guid EnsureTenantContext()
    {
        if (!CurrentTenant.Id.HasValue)
        {
            throw new AbpAuthorizationException("Vendor profile is tenant scoped and not available for host context.");
        }

        return CurrentTenant.Id.Value;
    }
}
