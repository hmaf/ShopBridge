using ShopBridge.Domain.Entities;

namespace ShopBridge.Application.Abstractions.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<int> IncreaseStockAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken);

    Task<int> DecreaseStockAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken);
}
