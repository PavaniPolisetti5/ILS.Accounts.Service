using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace ILS.Accounts.Endpoints.Extensions.DependencyInjection;

//Code is considered covered by analysis tools but there are no direct tests for the extensions
[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterEndpoints(this IServiceCollection services)
    {
        return services;
    }
}
