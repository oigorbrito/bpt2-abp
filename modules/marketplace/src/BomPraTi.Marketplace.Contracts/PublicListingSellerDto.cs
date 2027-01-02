namespace BomPraTi.Marketplace.Contracts;

/// <summary>
/// Seller facts shown on public listings. The WhatsApp number is not exposed here; a buyer gets it
/// from the Lead endpoint (POST /api/app/lead), which records the contact and is rate limited.
/// </summary>
public sealed record PublicListingSellerDto(
    Guid SellerId,
    string? DisplayName,
    bool HasWhatsAppContact);
