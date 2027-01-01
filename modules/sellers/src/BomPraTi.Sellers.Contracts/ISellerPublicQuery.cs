using Volo.Abp.Application.Services;

namespace BomPraTi.Sellers.Contracts;

public interface ISellerPublicQuery : IApplicationService
{
    Task<SellerPublicProfileDto?> GetAsync(Guid sellerId, CancellationToken cancellationToken = default);
}
