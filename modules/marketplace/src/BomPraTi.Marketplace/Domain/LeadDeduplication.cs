using System.Security.Cryptography;
using System.Text;

namespace BomPraTi.Marketplace.Domain;

/// <summary>
/// Rules for recognising a repeated contact from the same buyer to the same Listing.
/// Authenticated buyers are recognised by user id; anonymous buyers by an opaque per-browser
/// contact key, of which only a SHA-256 is stored.
/// </summary>
public static class LeadDeduplication
{
    public const int ContactKeyHashLength = 64;
    public const int MaxContactKeyLength = 128;

    /// <summary>
    /// Hash of a usable contact key, or null when the key is missing or malformed (treated as "no key":
    /// the Lead is still recorded, just not deduplicated).
    /// </summary>
    public static string? HashContactKey(string? contactKey)
    {
        if (string.IsNullOrWhiteSpace(contactKey))
        {
            return null;
        }

        var trimmed = contactKey.Trim();
        if (trimmed.Length is < 16 or > MaxContactKeyLength || !trimmed.All(IsAllowedKeyCharacter))
        {
            return null;
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(trimmed)));
    }

    /// <summary>Earliest creation time that still counts as the same contact.</summary>
    public static DateTime WindowStartUtc(DateTime nowUtc, TimeSpan window)
    {
        if (window <= TimeSpan.Zero)
        {
            return DateTime.MaxValue;
        }

        return DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc) - window;
    }

    private static bool IsAllowedKeyCharacter(char c) => char.IsAsciiLetterOrDigit(c) || c is '-' or '_';
}
