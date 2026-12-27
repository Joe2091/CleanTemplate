using CleanTemplate.Application.Interfaces;

namespace CleanTemplate.Infrastructure;

internal sealed class UnitOfWork(DataContext context) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
