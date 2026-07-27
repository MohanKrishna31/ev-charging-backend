using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace nApps.Futs.Customers;

public class CustomerDto : FullAuditedEntityDto<Guid>
{
    public Guid IdentityUserId { get; set; }

    public string MobileNumber { get; set; } = default!;

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? ProfilePhoto { get; set; }

    public decimal WalletBalance { get; set; }

    public string PreferredLanguage { get; set; } = default!;

    public DateTime? DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public CustomerStatus Status { get; set; }

    public string ReferralCode { get; set; } = default!;

    public string? ReferredBy { get; set; }

    public bool IsProfileCompleted { get; set; }

    public DateTime? LastLoginTime { get; set; }
}