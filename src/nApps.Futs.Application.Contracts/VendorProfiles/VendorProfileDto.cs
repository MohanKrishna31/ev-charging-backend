using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.VendorProfiles;

public class VendorProfileDto
{
    [StringLength(64)]
    public string? VendorCode { get; set; }

    [StringLength(256)]
    public string? LegalName { get; set; }

    [StringLength(256)]
    public string? DisplayName { get; set; }

    [StringLength(128)]
    public string? BusinessType { get; set; }

    [StringLength(128)]
    public string? RegistrationNumber { get; set; }

    [StringLength(64)]
    public string? GSTNumber { get; set; }

    [StringLength(64)]
    public string? PANNumber { get; set; }

    [StringLength(128)]
    public string? TaxIdentificationNumber { get; set; }

    [StringLength(256)]
    public string? Website { get; set; }

    [StringLength(256)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(32)]
    public string? Phone { get; set; }

    [StringLength(32)]
    public string? AlternatePhone { get; set; }

    [StringLength(64)]
    public string? PrimaryContactId { get; set; }

    [StringLength(128)]
    public string? Country { get; set; }

    [StringLength(128)]
    public string? State { get; set; }

    [StringLength(128)]
    public string? City { get; set; }

    [StringLength(1024)]
    public string? Location { get; set; }

    [StringLength(32)]
    public string? Latitude { get; set; }

    [StringLength(32)]
    public string? Longitude { get; set; }

    [StringLength(64)]
    public string? Timezone { get; set; }

    [StringLength(16)]
    public string? Currency { get; set; }

    [StringLength(8192)]
    public string? AdditionalInfoJson { get; set; }

    [StringLength(2048)]
    public string? Remarks { get; set; }
}
