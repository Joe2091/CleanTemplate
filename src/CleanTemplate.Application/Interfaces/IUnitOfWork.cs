namespace CleanTemplate.Application.Interfaces;

public interface IUnitOfWork
{
    /// <summary>Saves every change made through the repositories in one transaction.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
