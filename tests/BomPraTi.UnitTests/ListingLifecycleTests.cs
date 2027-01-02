using BomPraTi.Marketplace.Domain;
using Volo.Abp;
using Volo.Abp.Authorization;
using Xunit;

namespace BomPraTi.UnitTests;

public class ListingLifecycleTests
{
    private static readonly Guid SellerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly DateTime FirstPublish = new(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);

    private static Listing NewDraft() => new(Guid.NewGuid(), SellerId, Guid.NewGuid(), "  Civic 2020  ", 100_000m);

    [Fact]
    public void New_listing_is_a_trimmed_draft()
    {
        var listing = NewDraft();
        Assert.Equal(ListingStatus.Draft, listing.Status);
        Assert.Equal("Civic 2020", listing.Title);
        Assert.Null(listing.FirstPublishedAtUtc);
    }

    [Fact]
    public void Publish_keeps_the_first_publication_time()
    {
        var listing = NewDraft();
        listing.Publish(FirstPublish);
        listing.Pause();
        listing.Publish(FirstPublish.AddDays(3));

        Assert.Equal(ListingStatus.Published, listing.Status);
        Assert.Equal(FirstPublish, listing.FirstPublishedAtUtc);
    }

    [Fact]
    public void Draft_cannot_be_paused()
    {
        Assert.Throws<InvalidOperationException>(() => NewDraft().Pause());
    }

    [Fact]
    public void Archived_listing_is_immutable()
    {
        var listing = NewDraft();
        listing.Archive();
        Assert.Throws<InvalidOperationException>(() => listing.ChangePrice(1m));
        Assert.Throws<InvalidOperationException>(() => listing.Publish(FirstPublish));
    }

    [Fact]
    public void Moderation_requires_published_and_blocks_changes_until_restored()
    {
        var listing = NewDraft();
        Assert.Throws<BusinessException>(() => listing.Moderate());

        listing.Publish(FirstPublish);
        listing.Moderate();
        Assert.Equal(ListingStatus.Moderated, listing.Status);
        Assert.Throws<BusinessException>(() => listing.ChangeTitle("Outro"));
        Assert.Throws<BusinessException>(() => listing.Archive());

        listing.RestoreFromModeration();
        Assert.Equal(ListingStatus.Published, listing.Status);
        Assert.Throws<BusinessException>(() => listing.RestoreFromModeration());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Price_must_be_positive(decimal price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NewDraft().ChangePrice(price));
    }

    [Fact]
    public void Details_are_normalized_and_validated()
    {
        var listing = NewDraft();
        listing.ChangeDetails(" Único dono ", 2020, 35_000, "  Prata ", " Porto Alegre ", " rs ");

        Assert.Equal("Único dono", listing.Description);
        Assert.Equal("Prata", listing.Color);
        Assert.Equal("Porto Alegre", listing.City);
        Assert.Equal("RS", listing.StateCode);

        Assert.Throws<ArgumentException>(() => listing.ChangeDetails("x", 2020, 1, null, "Cidade", "R1"));
        Assert.Throws<ArgumentOutOfRangeException>(() => listing.ChangeDetails("x", 1800, 1, null, "Cidade", "RS"));
        Assert.Throws<ArgumentOutOfRangeException>(() => listing.ChangeDetails("x", 2020, -1, null, "Cidade", "RS"));
        Assert.Throws<ArgumentException>(() => listing.ChangeDetails(new string('x', 4001), 2020, 1, null, "Cidade", "RS"));
    }

    [Fact]
    public void Only_the_owner_passes_the_ownership_check()
    {
        var listing = NewDraft();
        listing.EnsureOwnedBy(SellerId);
        Assert.Throws<AbpAuthorizationException>(() => listing.EnsureOwnedBy(Guid.NewGuid()));
    }
}
