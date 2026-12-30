using Microsoft.EntityFrameworkCore;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Domain.Entities;
using ShopBridge.Infra.Persistence;
using System.Runtime.CompilerServices;

namespace ShopBridge.Infra.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<int> DecreaseStockAsync(
        Guid productId, 
        int quantity, 
        CancellationToken cancellationToken)
    {
        return await _dbSet
            .Where(o =>
                o.Id == productId &&
                o.Stock >= quantity)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(o => o.Stock, o => o.Stock - quantity)
                    .SetProperty(o => o.UDate, o => DateTime.Now),
                cancellationToken);
    }

    public async Task<int> IncreaseStockAsync(
        Guid productId, 
        int quantity, 
        CancellationToken cancellationToken)
    {
        return await _dbSet
            .Where(o=>
                o.Id ==  productId &&
                o.Stock >= quantity)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(o=>o.Stock, o => o.Stock + quantity)
                    .SetProperty(o=>o.UDate, o=> DateTime.Now),
                cancellationToken);
    }
}
