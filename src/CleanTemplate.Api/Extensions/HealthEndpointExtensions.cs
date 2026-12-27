using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace CleanTemplate.Api.Extensions;

public static class HealthEndpointExtensions
{
    public static void MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // Live: the process responds. Ready: its dependencies, such as the database, respond too.
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        endpoints.MapHealthChecks("/health/ready");
    }
}
