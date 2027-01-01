using BomPraTi.Sellers.Contracts;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.DependencyInjection;

namespace BomPraTi.Sellers.Services;

[AllowAnonymous]
// IncludeSelf: the ABP conventional controller resolves the concrete app service; exposing only the
// interface made GET /api/app/seller-public-query fail with 500 (component not registered).
[ExposeServices(typeof(ISellerPublicQuery), IncludeSelf = true)]
public sealed class SellerPublicQueryAppService : ISellerPublicQuery, ITransientDependency
{
    private readonly ISellerPublicReader _reader;

    public SellerPublicQueryAppService(ISellerPublicReader reader)
    {
        _reader = reader;
    }

    public Task<SellerPublicContactDto?> GetAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        return _reader.GetAsync(sellerId, cancellationToken);
    }
}
