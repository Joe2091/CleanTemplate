using CleanTemplate.Application.Interfaces;
using CleanTemplate.Infrastructure.Interceptors;
using CleanTemplate.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CleanTemplate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("The connection string 'ConnectionStrings:Database' is not configured.");
        }

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<ISaveChangesInterceptor, AuditInterceptor>();

        services.AddDbContext<DataContext>((provider, options) => options
#if (UseSqlServer)
            .UseSqlServer(connectionString, sqlServer => sqlServer.EnableRetryOnFailure())
#elif (UsePostgres)
            .UseNpgsql(connectionString, postgres => postgres.EnableRetryOnFailure())
#else
            .UseSqlite(connectionString)
#endif
            .AddInterceptors(provider.GetServices<ISaveChangesInterceptor>()));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHealthChecks().AddDbContextCheck<DataContext>("database");

        return services;
    }
}
