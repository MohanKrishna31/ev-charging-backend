using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace nApps.Futs.Customers;

public class Customer : FullAuditedAggregateRoot<Guid>
{
    public Guid IdentityUserId { get; protected set; }

    public string MobileNumber { get; protected set; }

    public string? FullName { get; protected set; }

    public string? Email { get; protected set; }

    public string? ProfilePhoto { get; protected set; }

    public decimal WalletBalance { get; protected set; }

    public string PreferredLanguage { get; protected set; }

    public DateTime? DateOfBirth { get; protected set; }

    public Gender Gender { get; protected set; }

    public CustomerStatus Status { get; protected set; }

    public string ReferralCode { get; protected set; }

    public string? ReferredBy { get; protected set; }

    public bool IsProfileCompleted { get; protected set; }

    public DateTime? LastLoginTime { get; protected set; }

    public string? FcmToken { get; protected set; }

    protected Customer()
    {
    }

    public Customer(
        Guid id,
        Guid identityUserId,
        string mobileNumber)
        : base(id)
    {
        IdentityUserId = identityUserId;
        MobileNumber = mobileNumber;

        WalletBalance = 0;

        PreferredLanguage = "en";

        Gender = Gender.Unknown;

        Status = CustomerStatus.Active;

        ReferralCode = GenerateReferralCode();

        IsProfileCompleted = false;
    }

    public void UpdateProfile(
        string? fullName,
        string? email,
        DateTime? dateOfBirth,
        Gender gender,
        string preferredLanguage)
    {
        FullName = fullName;
        Email = email;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        PreferredLanguage = preferredLanguage;

        IsProfileCompleted =
            !string.IsNullOrWhiteSpace(FullName);
    }

    public void UpdateProfilePhoto(string? profilePhoto)
    {
        ProfilePhoto = profilePhoto;
    }

    public void UpdateFcmToken(string? token)
    {
        FcmToken = token;
    }

    public void UpdateLastLogin()
    {
        LastLoginTime = DateTime.UtcNow;
    }

    public void AddWallet(decimal amount)
    {
        WalletBalance += amount;
    }

    public void DeductWallet(decimal amount)
    {
        if (WalletBalance < amount)
        {
            throw new InvalidOperationException("Insufficient wallet balance.");
        }

        WalletBalance -= amount;
    }

    public void Block()
    {
        Status = CustomerStatus.Blocked;
    }

    public void Activate()
    {
        Status = CustomerStatus.Active;
    }

    public void DeleteAccount()
    {
        Status = CustomerStatus.Deleted;
    }

    private static string GenerateReferralCode()
    {
        return Guid.NewGuid()
            .ToString("N")
            .Substring(0, 8)
            .ToUpperInvariant();
    }
}