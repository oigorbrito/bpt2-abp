namespace BomPraTi.Marketplace.Contracts;

/// <param name="WhatsAppNumber">Seller's WhatsApp number (digits only), or null when the Seller has none.</param>
/// <param name="Deduplicated">True when an earlier Lead from the same buyer for the same Listing was reused.</param>
public sealed record LeadDto(
    Guid Id,
    Guid ListingId,
    Guid? UserId,
    string Channel,
    DateTime CreatedAtUtc,
    string? WhatsAppNumber,
    bool Deduplicated);
