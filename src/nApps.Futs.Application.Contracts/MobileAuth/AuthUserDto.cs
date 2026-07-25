using System;

namespace nApps.Futs.MobileAuth;

public class AuthUserDto
{
    public Guid Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string MobileNumber { get; set; } = string.Empty;

    public string[] Roles { get; set; } = [];

    public Guid? TenantId { get; set; }
}