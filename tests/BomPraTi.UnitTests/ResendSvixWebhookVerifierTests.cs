using System.Security.Cryptography;
using System.Text;
using BomPraTi.Services;
using Xunit;

namespace BomPraTi.UnitTests;

public class ResendSvixWebhookVerifierTests
{
    private static readonly byte[] Key = Encoding.UTF8.GetBytes("bpt2-unit-test-signing-key-32byt");
    private static readonly string Secret = "whsec_" + Convert.ToBase64String(Key);
    private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
    private const string EventId = "msg_unit_test";
    private const string Body = "{\"type\":\"email.delivered\"}";

    private static string Timestamp(DateTimeOffset at) => at.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static string Sign(string eventId, string timestamp, string body, byte[]? key = null)
    {
        var hash = HMACSHA256.HashData(key ?? Key, Encoding.UTF8.GetBytes($"{eventId}.{timestamp}.{body}"));
        return "v1," + Convert.ToBase64String(hash);
    }

    [Fact]
    public void Accepts_valid_signature_inside_tolerance()
    {
        var ts = Timestamp(Now.AddMinutes(-4));
        Assert.True(ResendSvixWebhookVerifier.Verify(Secret, EventId, ts, Sign(EventId, ts, Body), Body, Now));
    }

    [Fact]
    public void Accepts_when_any_v1_signature_in_the_header_matches()
    {
        var ts = Timestamp(Now);
        var header = $"v1,{Convert.ToBase64String(new byte[32])} v2,ignored {Sign(EventId, ts, Body)}";
        Assert.True(ResendSvixWebhookVerifier.Verify(Secret, EventId, ts, header, Body, Now));
    }

    [Fact]
    public void Rejects_tampered_body()
    {
        var ts = Timestamp(Now);
        Assert.False(ResendSvixWebhookVerifier.Verify(Secret, EventId, ts, Sign(EventId, ts, Body), Body + " ", Now));
    }

    [Fact]
    public void Rejects_signature_from_another_key()
    {
        var ts = Timestamp(Now);
        var otherKey = Encoding.UTF8.GetBytes("another-key-that-is-not-the-real");
        Assert.False(ResendSvixWebhookVerifier.Verify(Secret, EventId, ts, Sign(EventId, ts, Body, otherKey), Body, Now));
    }

    [Fact]
    public void Rejects_replayed_event_id()
    {
        var ts = Timestamp(Now);
        Assert.False(ResendSvixWebhookVerifier.Verify(Secret, "msg_other", ts, Sign(EventId, ts, Body), Body, Now));
    }

    [Theory]
    [InlineData(-6)]
    [InlineData(6)]
    public void Rejects_timestamp_outside_tolerance(int minutes)
    {
        var ts = Timestamp(Now.AddMinutes(minutes));
        Assert.False(ResendSvixWebhookVerifier.Verify(Secret, EventId, ts, Sign(EventId, ts, Body), Body, Now));
    }

    [Theory]
    [InlineData("whsec_not-base64!")]
    [InlineData("no-prefix")]
    public void Rejects_malformed_secret(string secret)
    {
        var ts = Timestamp(Now);
        Assert.False(ResendSvixWebhookVerifier.Verify(secret, EventId, ts, Sign(EventId, ts, Body), Body, Now));
    }

    [Theory]
    [InlineData("")]
    [InlineData("-1")]
    [InlineData("12.5")]
    [InlineData("99999999999999999999")]
    public void Rejects_malformed_timestamp(string timestamp)
    {
        Assert.False(ResendSvixWebhookVerifier.Verify(Secret, EventId, timestamp, Sign(EventId, timestamp, Body), Body, Now));
    }

    [Theory]
    [InlineData("v1,%%%")]
    [InlineData("v1")]
    [InlineData("")]
    public void Rejects_malformed_signature_header(string header)
    {
        Assert.False(ResendSvixWebhookVerifier.Verify(Secret, EventId, Timestamp(Now), header, Body, Now));
    }
}
