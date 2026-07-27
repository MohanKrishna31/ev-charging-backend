using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using nApps.Futs.MobileAuth;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.OpenIddict;
using Volo.Abp.OpenIddict.ExtensionGrantTypes;
using nApps.Futs;
using Volo.Abp.Security.Claims;

namespace nApps.Futs.Web.OpenIddict;

public class OtpTokenExtensionGrant : ITokenExtensionGrant
{
    public string Name => OtpGrantConstants.GrantType;

    public async Task<IActionResult> HandleAsync(ExtensionGrantContext context)
    {
        var mobile = context.Request.GetParameter(OtpGrantConstants.MobileNumber)?.ToString();

        var otp = context.Request.GetParameter(OtpGrantConstants.Otp)?.ToString();

        if (string.IsNullOrWhiteSpace(mobile) || string.IsNullOrWhiteSpace(otp))
        {
            return InvalidRequest();
        }

        var loginManager = context.HttpContext.RequestServices.GetRequiredService<IMobileLoginManager>();

        var user = await loginManager.LoginAsync(mobile, otp);

        var signInManager = context.HttpContext.RequestServices.GetRequiredService<SignInManager<Volo.Abp.Identity.IdentityUser>>();

        var principal = await signInManager.CreateUserPrincipalAsync(user);

        principal.SetScopes(new[]{
            OpenIddictConstants.Scopes.Profile,
            OpenIddictConstants.Scopes.Email,
            OpenIddictConstants.Scopes.Roles,
            OpenIddictConstants.Scopes.OfflineAccess
        });

        principal.SetResources(await GetResourcesAsync(context, principal.GetScopes()));
        principal.SetAudiences("Futs");
        var abpClaimsPrincipalManager = context.HttpContext.RequestServices.GetRequiredService<AbpOpenIddictClaimsPrincipalManager>();

        await abpClaimsPrincipalManager.HandleAsync(context.Request, principal);

        return new Microsoft.AspNetCore.Mvc.SignInResult(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme, principal);
    }
    private static ForbidResult InvalidRequest()
    {
        return new ForbidResult(
            new[]
            {
            OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
            },
            new AuthenticationProperties(
                new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error]
                        = OpenIddictConstants.Errors.InvalidRequest
                }));
    }
    private static async Task<IEnumerable<string>> GetResourcesAsync(
    ExtensionGrantContext context,
    ImmutableArray<string> scopes)
    {
        var resources = new List<string>();

        if (!scopes.Any())
        {
            return resources;
        }

        var scopeManager = context.HttpContext.RequestServices
            .GetRequiredService<IOpenIddictScopeManager>();

        await foreach (var resource in scopeManager.ListResourcesAsync(scopes))
        {
            resources.Add(resource);
        }

        return resources;
    }
}