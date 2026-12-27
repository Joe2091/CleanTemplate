using CleanTemplate.Application.Common;
using CleanTemplate.Application.Interfaces;
using CleanTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace CleanTemplate.Infrastructure.Repositories;

public class Repository<TEntity>(DataContext context) : IRepository<TEntity>
    where TEntity : BaseEntity
{
    protected DbSet<TEntity> Entities { get; } = context.Set<TEntity>();

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Entities.FindAsync([id], cancellationToken);

    public async Task<PagedResult<TEntity>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await Entities.CountAsync(cancellationToken);

        var items = await Entities
            .AsNoTracking()
            .OrderByDescending(entity => entity.CreatedAtUtc)
            .ThenBy(entity => entity.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TEntity>(items, request.Page, request.PageSize, totalCount);
    }

    public void Add(TEntity entity) => Entities.Add(entity);

    public void Remove(TEntity entity) => Entities.Remove(entity);
}
