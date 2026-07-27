using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace nApps.Futs.Customers;

public class UpdateCustomerDto
{
    public string? FullName { get; set; }

    public string? Email { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string PreferredLanguage { get; set; } = "en";
}
