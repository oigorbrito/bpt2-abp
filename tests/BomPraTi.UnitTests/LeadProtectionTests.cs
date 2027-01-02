using System.Net;
using System.Security.Claims;
using BomPraTi.Marketplace.Domain;
using BomPraTi.Security;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace BomPraTi.UnitTests;

public class LeadDeduplicationTests
{
    [Fact]
    public void Same_key_hashes_the_same_and_the_hash_is_not_the_key()
    {
        const string key = "0f8d3c1e-4b6a-4e2f-9c7d-1a2b3c4d5e6f";
        var hash = LeadDeduplication.HashContactKey(key);

        Assert.NotNull(hash);
        Assert.Equal(LeadDeduplication.ContactKeyHashLength, hash!.Length);
        Assert.Equal(hash, LeadDeduplication.HashContactKey("  " + key + " "));
        Assert.DoesNotContain(key, hash);
        Assert.NotEqual(hash, LeadDeduplication.HashContactKey("0f8d3c1e-4b6a-4e2f-9c7d-1a2b3c4d5e70"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("too-short")]
    [InlineData("has spaces inside the key value")]
    [InlineData("semicolon;not-allowed-0123456789")]
    public void Unusable_keys_mean_no_deduplication(string? key)
    {
        Assert.Null(LeadDeduplication.HashContactKey(key));
    }

    [Fact]
    public void Keys_longer_than_the_limit_are_ignored()
    {
        Assert.Null(LeadDeduplication.HashContactKey(new string('a', LeadDeduplication.MaxContactKeyLength + 1)));
        Assert.NotNull(LeadDeduplication.HashContactKey(new string('a', LeadDeduplication.MaxContactKeyLength)));
    }

    [Fact]
    public void Window_start_is_now_minus_window_and_zero_disables()
    {
        var now = new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        Assert.Equal(now.AddMinutes(-30), LeadDeduplication.WindowStartUtc(now, TimeSpan.FromMinutes(30)));
        Assert.Equal(DateTime.MaxValue, LeadDeduplication.WindowStartUtc(now, TimeSpan.Zero));
        Assert.Equal(DateTime.MaxValue, LeadDeduplication.WindowStartUtc(now, TimeSpan.FromMinutes(-1)));
    }

    [Fact]
    public void Lead_rejects_a_hash_of_the_wrong_length()
    {
        Assert.Throws<ArgumentException>(() =>
            new Lead(Guid.NewGuid(), Guid.NewGuid(), null, "WhatsApp", DateTime.UtcNow, "abc"));

        var hash = LeadDeduplication.HashContactKey("0f8d3c1e-4b6a-4e2f-9c7d-1a2b3c4d5e6f");
        var lead = new Lead(Guid.NewGuid(), Guid.NewGuid(), null, "WhatsApp", DateTime.UtcNow, hash);
        Assert.Equal(hash, lead.ContactKeyHash);
    }
}

public class LeadRateLimitingTests
{
    private static readonly LeadRateLimitOptions Options = new() { AuthenticatedPermitLimit = 10, AnonymousPermitLimit = 60 };

    private static DefaultHttpContext Context(string method, string path, string? userId = null, string ip = "203.0.113.7")
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = path;
        context.Connection.RemoteIpAddress = IPAddress.Parse(ip);
        if (userId is not null)
        {
            context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", userId)], "Bearer"));
        }

        return context;
    }

    [Theory]
    [InlineData("POST", "/api/app/lead", true)]
    [InlineData("post", "/API/App/Lead", true)]
    [InlineData("GET", "/api/app/lead", false)]
    [InlineData("POST", "/api/app/lead-inbox", false)]
    [InlineData("POST", "/api/app/listing-command", false)]
    public void Only_lead_creation_is_limited(string method, string path, bool limited)
    {
        Assert.Equal(limited, LeadRateLimiting.IsLeadCreation(Context(method, path).Request));
    }

    [Fact]
    public void Authenticated_requests_are_partitioned_by_user_with_the_user_limit()
    {
        var (key, limit) = LeadRateLimiting.Partition(Context("POST", "/api/app/lead", userId: "user-1"), Options);
        Assert.Equal("user:user-1", key);
        Assert.Equal(10, limit);

        var (otherKey, _) = LeadRateLimiting.Partition(Context("POST", "/api/app/lead", userId: "user-2"), Options);
        Assert.NotEqual(key, otherKey);
    }

    [Fact]
    public void Anonymous_requests_are_partitioned_by_address_with_the_anonymous_limit()
    {
        var (key, limit) = LeadRateLimiting.Partition(Context("POST", "/api/app/lead", ip: "198.51.100.4"), Options);
        Assert.Equal("ip:198.51.100.4", key);
        Assert.Equal(60, limit);
    }
}
