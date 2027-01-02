using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace BomPraTi.Security;

/// <summary>Bound from configuration section "RateLimiting:Leads".</summary>
public sealed class LeadRateLimitOptions
{
    public const string SectionName = "RateLimiting:Leads";

    public bool Enabled { get; set; } = true;

    /// <summary>Lead creations per window for one authenticated user.</summary>
    public int AuthenticatedPermitLimit { get; set; } = 10;

    /// <summary>
    /// Lead creations per window for one anonymous client address. Higher than the authenticated limit
    /// because the public web calls the API server-side, so its anonymous buyers share one address; the
    /// public web applies its own per-buyer limit in front of this one.
    /// </summary>
    public int AnonymousPermitLimit { get; set; } = 60;

    public TimeSpan Window { get; set; } = TimeSpan.FromMinutes(1);
}

/// <summary>
/// Fixed-window limit on POST /api/app/lead, partitioned by user id when authenticated and by remote
/// address otherwise. Every other request is not limited.
/// </summary>
public static class LeadRateLimiting
{
    public const string LeadPath = "/api/app/lead";

    public static bool IsLeadCreation(HttpRequest request) =>
        HttpMethods.IsPost(request.Method)
        && request.Path.Equals(LeadPath, StringComparison.OrdinalIgnoreCase);

    /// <summary>Partition key and permit limit for a Lead creation request.</summary>
    public static (string Key, int PermitLimit) Partition(HttpContext context, LeadRateLimitOptions options)
    {
        var userId = context.User.FindFirstValue("sub") ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (context.User.Identity?.IsAuthenticated == true && !string.IsNullOrEmpty(userId))
        {
            return ("user:" + userId, options.AuthenticatedPermitLimit);
        }

        var address = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return ("ip:" + address, options.AnonymousPermitLimit);
    }

    public static IServiceCollection AddLeadRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(LeadRateLimitOptions.SectionName).Get<LeadRateLimitOptions>() ?? new LeadRateLimitOptions();
        if (options.AuthenticatedPermitLimit <= 0 || options.AnonymousPermitLimit <= 0 || options.Window <= TimeSpan.Zero)
        {
            throw new InvalidOperationException($"{LeadRateLimitOptions.SectionName}: permit limits and window must be positive.");
        }

        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.OnRejected = (context, _) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };

            limiter.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                if (!options.Enabled || !IsLeadCreation(context.Request))
                {
                    return RateLimitPartition.GetNoLimiter("unlimited");
                }

                var (key, permitLimit) = Partition(context, options);
                return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = options.Window,
                    QueueLimit = 0,
                    AutoReplenishment = true,
                });
            });
        });

        return services;
    }
}
