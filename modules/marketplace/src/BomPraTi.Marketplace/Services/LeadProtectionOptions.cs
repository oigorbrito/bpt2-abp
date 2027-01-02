namespace BomPraTi.Marketplace.Services;

/// <summary>Bound from configuration section "Marketplace:Leads".</summary>
public sealed class LeadProtectionOptions
{
    public const string SectionName = "Marketplace:Leads";

    /// <summary>
    /// A new contact from the same buyer to the same Listing inside this window reuses the earlier Lead.
    /// Default 30 minutes; zero or negative disables deduplication.
    /// </summary>
    public TimeSpan DeduplicationWindow { get; set; } = TimeSpan.FromMinutes(30);
}
