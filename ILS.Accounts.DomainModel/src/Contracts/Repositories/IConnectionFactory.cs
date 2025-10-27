using System.Data;

namespace ILS.Accounts.DomainModel.Contracts.Repositories;

public interface IConnectionFactory
{
    IDbConnection Connection { get; }
}
