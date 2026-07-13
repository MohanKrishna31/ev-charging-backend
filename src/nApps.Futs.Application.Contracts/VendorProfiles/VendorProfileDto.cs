using System.ComponentModel.DataAnnotations;

namespace nApps.Futs.VendorProfiles;

public class VendorProfileDto
{
    [Required(ErrorMessage = "Vendor Code is required")]
    [StringLength(64, ErrorMessage = "Vendor Code cannot exceed 64 characters")]
    public string? VendorCode { get; set; }

    [Required(ErrorMessage = "Legal Name is required")]
    [StringLength(256, ErrorMessage = "Legal Name cannot exceed 256 characters")]
    public string? LegalName { get; set; }

    [Required(ErrorMessage = "Display Name is required")]
    [StringLength(256, ErrorMessage = "Display Name cannot exceed 256 characters")]
    public string? DisplayName { get; set; }

    [Required(ErrorMessage = "Business Type is required")]
    [StringLength(128, ErrorMessage = "Business Type cannot exceed 128 characters")]
    public string? BusinessType { get; set; }

    [Required(ErrorMessage = "Registration Number is required")]
    [StringLength(128, ErrorMessage = "Registration Number cannot exceed 128 characters")]
    public string? RegistrationNumber { get; set; }

    [Required(ErrorMessage = "GST Number is required")]
    [StringLength(64, ErrorMessage = "GST Number cannot exceed 64 characters")]
    public string? GSTNumber { get; set; }

    [Required(ErrorMessage = "PAN Number is required")]
    [StringLength(64, ErrorMessage = "PAN Number cannot exceed 64 characters")]
    public string? PANNumber { get; set; }

    [Required(ErrorMessage = "Tax Identification Number is required")]
    [StringLength(128, ErrorMessage = "Tax Identification Number cannot exceed 128 characters")]
    public string? TaxIdentificationNumber { get; set; }

    [Required(ErrorMessage = "Website is required")]
    [StringLength(256, ErrorMessage = "Website cannot exceed 256 characters")]
    public string? Website { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Phone is required")]
    [StringLength(32, ErrorMessage = "Phone cannot exceed 32 characters")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Alternate Phone is required")]
    [StringLength(32, ErrorMessage = "Alternate Phone cannot exceed 32 characters")]
    public string? AlternatePhone { get; set; }

    [Required(ErrorMessage = "Primary Contact ID is required")]
    [StringLength(64, ErrorMessage = "Primary Contact ID cannot exceed 64 characters")]
    public string? PrimaryContactId { get; set; }

    [Required(ErrorMessage = "Country is required")]
    [StringLength(128, ErrorMessage = "Country cannot exceed 128 characters")]
    public string? Country { get; set; }

    [Required(ErrorMessage = "State is required")]
    [StringLength(128, ErrorMessage = "State cannot exceed 128 characters")]
    public string? State { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(128, ErrorMessage = "City cannot exceed 128 characters")]
    public string? City { get; set; }

    [Required(ErrorMessage = "Location is required")]
    [StringLength(1024, ErrorMessage = "Location cannot exceed 1024 characters")]
    public string? Location { get; set; }

    [Required(ErrorMessage = "Latitude is required")]
    [StringLength(32, ErrorMessage = "Latitude cannot exceed 32 characters")]
    public string? Latitude { get; set; }

    [Required(ErrorMessage = "Longitude is required")]
    [StringLength(32, ErrorMessage = "Longitude cannot exceed 32 characters")]
    public string? Longitude { get; set; }

    [Required(ErrorMessage = "Timezone is required")]
    [StringLength(64, ErrorMessage = "Timezone cannot exceed 64 characters")]
    public string? Timezone { get; set; }

    [Required(ErrorMessage = "Currency is required")]
    [StringLength(16, ErrorMessage = "Currency cannot exceed 16 characters")]
    public string? Currency { get; set; }

    [Required(ErrorMessage = "Additional Info is required")]
    [StringLength(8192, ErrorMessage = "Additional Info cannot exceed 8192 characters")]
    public string? AdditionalInfoJson { get; set; }

    [Required(ErrorMessage = "Remarks are required")]
    [StringLength(2048, ErrorMessage = "Remarks cannot exceed 2048 characters")]
    public string? Remarks { get; set; }
}