using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace nApps.Futs.Customers;

public class CustomerProfileDto
{
    public Guid Id { get; set; }

    public string MobileNumber { get; set; } = default!;

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? ProfilePhoto { get; set; }

    public decimal WalletBalance { get; set; }

    public string PreferredLanguage { get; set; } = default!;

    public DateTime? DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public bool IsProfileCompleted { get; set; }

    public string ReferralCode { get; set; }
}
