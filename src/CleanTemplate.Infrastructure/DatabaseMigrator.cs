using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CleanTemplate.Infrastructure;

public static partial class DatabaseMigrator
{
    /// <summary>
    /// Applies pending migrations. Meant for development: in production, run migrations as a deployment step.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<DataContext>().Database;

        if (!database.GetMigrations().Any())
        {
            LogNoMigrations(scope.ServiceProvider.GetRequiredService<ILogger<DataContext>>());
            return;
        }

        await database.MigrateAsync();
    }

    [LoggerMessage(
        LogLevel.Warning,
        "There are no migrations yet, so the database has no tables. See the README for how to add the first one.")]
    private static partial void LogNoMigrations(ILogger logger);
}
