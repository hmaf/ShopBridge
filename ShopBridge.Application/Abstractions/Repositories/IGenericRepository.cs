using ShopBridge.Application.Common.Pagination;
using ShopBridge.Domain.Entities.Commons;
using System.Linq.Expressions;

namespace ShopBridge.Application.Abstractions.Repositories;

public interface IGenericRepository<T>
    where T : BaseEntity<Guid>
{
    Task<IReadOnlyList<T>> GetAll(
        CancellationToken cancellationToken = default);

    IQueryable<T> GetAllQuery();

    Task<PaginationResponse<T>> GetPaged(
        IQueryable<T> query,
        PaginationRequest request,
        CancellationToken cancellationToken = default);

    Task<T?> GetById(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> Any(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task Add(
        T entity,
        CancellationToken cancellationToken = default);

    void Update(T entity);

    void Delete(T entity);
}
