namespace BomPraTi.Sellers.Contracts;

/// <summary>
/// Public (anonymous) view of a Seller. The WhatsApp number is intentionally absent: it is disclosed
/// only through the Lead endpoint, which counts the contact and is rate limited.
/// </summary>
public sealed record SellerPublicProfileDto(
    Guid SellerId,
    string DisplayName,
    bool HasWhatsAppContact);
