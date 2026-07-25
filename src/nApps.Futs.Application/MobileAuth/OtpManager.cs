using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Caching;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace nApps.Futs.MobileAuth;

public class OtpManager : IOtpManager, ITransientDependency
{
    private readonly IDistributedCache<OtpCacheItem> _cache;
    private readonly IOtpSender _otpSender;
    private readonly OtpOptions _options;
    private readonly IClock _clock;

    public OtpManager(IDistributedCache<OtpCacheItem> cache,IOtpSender otpSender,IOptions<OtpOptions> options,IClock clock)
    {
        _cache = cache;
        _otpSender = otpSender;
        _options = options.Value;
        _clock = clock;
    }

    public async Task<string> GenerateAsync(string mobileNumber)
    {
        if (string.IsNullOrWhiteSpace(mobileNumber))
        {
            throw new BusinessException("Mobile number is required.");
        }

        var cacheKey = GetCacheKey(mobileNumber);

        var existingOtp = await _cache.GetAsync(cacheKey);

        if (existingOtp != null && existingOtp.LastSentAt.HasValue)
        {
            var seconds = (_clock.Now - existingOtp.LastSentAt.Value).TotalSeconds;

            if (seconds < _options.ResendCooldownSeconds)
            {
                throw new BusinessException($"Please wait {_options.ResendCooldownSeconds} seconds before requesting another OTP.");
            }
        }

        var otp = OtpGenerator.Generate();

        var cacheItem = new OtpCacheItem
        {
            Otp = otp,
            CreatedAt = _clock.Now,
            ExpireAt = _clock.Now.AddMinutes(_options.ExpiryMinutes),
            LastSentAt = _clock.Now,
            Attempts = 0,
            ResendCount = existingOtp?.ResendCount + 1 ?? 1,
            Verified = false
        };

        await _cache.SetAsync(cacheKey, cacheItem,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_options.ExpiryMinutes)
            });

        await _otpSender.SendAsync(mobileNumber, otp);
        return otp;
    }

    public Task<bool> ValidateAsync(string mobileNumber, string otp)
    {
        throw new NotImplementedException();
    }

    public Task InvalidateAsync(string mobileNumber)
    {
        throw new NotImplementedException();
    }

    public Task ResendAsync(string mobileNumber)
    {
        throw new NotImplementedException();
    }

    private static string GetCacheKey(string mobileNumber)
    {
        return $"{OtpConsts.CachePrefix}:{mobileNumber}";
    }
}