using ILS.ConnectionStrings.Client;
using ILS.Accounts.DomainModel.Contracts.Repositories;
using ILS.Accounts.Repositories.DbConnections;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace ILS.Accounts.Repositories.Extensions.DependencyInjection;

//Code is considered covered by analysis tools but there are no direct tests for the extensions
[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterRepository(this IServiceCollection services)
    {
        return services
            .AddScoped<IConnectionStringsClient, ConnectionStringsClient>()
            .AddScoped<IConnectionFactory, ConnectionFactory>()
            .AddScoped<IAccountsRepository, AccountsRepository>();
    }
}
