using BomPraTi.Marketplace.Contracts;
using BomPraTi.Marketplace.Data;
using BomPraTi.Marketplace.Domain;
using BomPraTi.Sellers.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Users;

namespace BomPraTi.Marketplace.Services;

[AllowAnonymous]
public class LeadAppService : ILeadAppService, ITransientDependency
{
    private const string WhatsAppChannel = "WhatsApp";

    private readonly MarketplaceDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly IPublicListingQuery _publicListings;
    private readonly ISellerPublicReader _sellers;
    private readonly IOptions<LeadProtectionOptions> _options;

    public LeadAppService(
        MarketplaceDbContext dbContext,
        ICurrentUser currentUser,
        IPublicListingQuery publicListings,
        ISellerPublicReader sellers,
        IOptions<LeadProtectionOptions> options)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _publicListings = publicListings;
        _sellers = sellers;
        _options = options;
    }

    public async Task<LeadDto> CreateAsync(Guid listingId, string? contactKey = null, CancellationToken cancellationToken = default)
    {
        var listing = await _publicListings.GetAsync(listingId, cancellationToken)
            ?? throw new EntityNotFoundException<Listing>(listingId);

        var seller = await _sellers.GetAsync(listing.Seller.SellerId, cancellationToken);
        var whatsAppNumber = string.IsNullOrWhiteSpace(seller?.WhatsAppNumber) ? null : seller.WhatsAppNumber;

        var now = DateTime.UtcNow;
        var userId = _currentUser.Id;
        var contactKeyHash = userId.HasValue ? null : LeadDeduplication.HashContactKey(contactKey);

        var existing = await FindRecentLeadAsync(listingId, userId, contactKeyHash, now, cancellationToken);
        if (existing is not null)
        {
            return ToDto(existing, whatsAppNumber, deduplicated: true);
        }

        var lead = new Lead(Guid.NewGuid(), listingId, userId, WhatsAppChannel, now, contactKeyHash);
        await _dbContext.Leads.AddAsync(lead, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(lead, whatsAppNumber, deduplicated: false);
    }

    private async Task<Lead?> FindRecentLeadAsync(
        Guid listingId,
        Guid? userId,
        string? contactKeyHash,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        if (!userId.HasValue && contactKeyHash is null)
        {
            return null;
        }

        var windowStart = LeadDeduplication.WindowStartUtc(nowUtc, _options.Value.DeduplicationWindow);
        if (windowStart == DateTime.MaxValue)
        {
            return null;
        }

        var query = _dbContext.Leads.AsNoTracking()
            .Where(x => x.ListingId == listingId && x.Channel == WhatsAppChannel && x.CreatedAtUtc >= windowStart);

        query = userId.HasValue
            ? query.Where(x => x.UserId == userId)
            : query.Where(x => x.UserId == null && x.ContactKeyHash == contactKeyHash);

        return await query.OrderByDescending(x => x.CreatedAtUtc).FirstOrDefaultAsync(cancellationToken);
    }

    private static LeadDto ToDto(Lead lead, string? whatsAppNumber, bool deduplicated) =>
        new(lead.Id, lead.ListingId, lead.UserId, lead.Channel, lead.CreatedAtUtc, whatsAppNumber, deduplicated);
}
