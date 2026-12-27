using System.Text.Json.Serialization;

namespace CleanTemplate.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        // Enums are sent and accepted by name only.
        var enumConverter = new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false);

        services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(enumConverter));

        // The OpenAPI document is generated from these options, not from the controller ones.
        services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(enumConverter));

        services.AddOpenApi();
        services.AddProblemDetails();

        return services;
    }
}
