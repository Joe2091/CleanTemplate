#if (!NoSample)
using CleanTemplate.Application.Interfaces;
using CleanTemplate.Application.Services;
#endif
using Microsoft.Extensions.DependencyInjection;

namespace CleanTemplate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
#if (!NoSample)
        services.AddScoped<ITodoItemService, TodoItemService>();

#endif
        return services;
    }
}
