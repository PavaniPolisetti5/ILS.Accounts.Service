using ILS.Accounts.DomainModel.Contracts.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;


namespace ILS.Accounts.Services.Extensions.DependencyInjection;

//Code is considered covered by analysis tools but there are no direct tests for the extensions
[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IAccountsService, AccountsService>();
        return services;
    }
}
