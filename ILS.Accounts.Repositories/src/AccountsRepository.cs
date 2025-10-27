using ILS.Accounts.DomainModel.Contracts.Repositories;
using ILS.Accounts.DomainModel;
using ILS.Dapper;

namespace ILS.Accounts.Repositories;

//Excluded because the class is only partially unit testable
[System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
public class AccountsRepository : IAccountsRepository
{
    private readonly IConnectionFactory _connectionFactory;

    public AccountsRepository(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
}
