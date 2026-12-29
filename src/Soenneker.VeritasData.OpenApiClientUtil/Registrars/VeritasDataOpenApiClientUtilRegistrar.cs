using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.VeritasData.HttpClients.Registrars;
using Soenneker.VeritasData.OpenApiClientUtil.Abstract;

namespace Soenneker.VeritasData.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class VeritasDataOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="VeritasDataOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddVeritasDataOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddVeritasDataOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IVeritasDataOpenApiClientUtil, VeritasDataOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="VeritasDataOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddVeritasDataOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddVeritasDataOpenApiHttpClientAsSingleton()
                .TryAddScoped<IVeritasDataOpenApiClientUtil, VeritasDataOpenApiClientUtil>();

        return services;
    }
}
