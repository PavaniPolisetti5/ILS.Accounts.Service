using ILS.Accounts.DomainModel.Contracts.Repositories;
using ILS.Accounts.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ILS.Accounts.Tests.Services;

public class AccountsServiceTests
{
    private readonly Mock<IAccountsRepository> _repositoryMock = new Mock<IAccountsRepository>();
}
