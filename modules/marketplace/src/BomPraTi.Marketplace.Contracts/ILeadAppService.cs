using Volo.Abp.Application.Services;

namespace BomPraTi.Marketplace.Contracts;

public interface ILeadAppService : IApplicationService
{
    /// <param name="listingId">Published Listing the buyer wants to contact.</param>
    /// <param name="contactKey">
    /// Optional opaque, per-browser key (the public web keeps it in an HttpOnly cookie) used to recognise
    /// repeated anonymous contacts. Only its SHA-256 is stored.
    /// </param>
    Task<LeadDto> CreateAsync(Guid listingId, string? contactKey = null, CancellationToken cancellationToken = default);
}
