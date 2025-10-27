using ILS.ConnectionStrings.Client;
using ILS.Accounts.DomainModel.Contracts.Repositories;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace ILS.Accounts.Repositories.DbConnections;

[ExcludeFromCodeCoverage]
public class ConnectionFactory : IConnectionFactory
{
    public const string DbEnvironmentKey = "DbConnection:Environment";
    public const string DbInstanceKey = "DbConnection:Instance";


    private readonly string _environment;
    private readonly string _instance;
    private readonly IConnectionStringsClient _connectionStringsClient;

    public ConnectionFactory(IConfiguration configuration, IConnectionStringsClient connectionStringsClient)
    {
        _environment = configuration[DbEnvironmentKey];
        _instance = configuration[DbInstanceKey];
        _connectionStringsClient = connectionStringsClient;
    }

    public IDbConnection Connection => new OracleConnection(
        _connectionStringsClient.GetAsync(_environment, _instance).GetAwaiter().GetResult()
        );
}
