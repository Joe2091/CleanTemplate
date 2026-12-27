using CleanTemplate.Application.Common;
using CleanTemplate.Domain.Common;

namespace CleanTemplate.Application.Interfaces;

/// <summary>
/// Basic data access for any entity. When an entity needs its own queries, add an interface that extends this one.
/// Changes are only saved by <see cref="IUnitOfWork.SaveChangesAsync"/>.
/// </summary>
public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns one page, newest first. The entities are read-only: changes to them are not saved.</summary>
    Task<PagedResult<TEntity>> GetPageAsync(PageRequest request, CancellationToken cancellationToken = default);

    void Add(TEntity entity);

    void Remove(TEntity entity);
}
