using ILS.Accounts.DomainModel;
using ILS.Accounts.Repositories;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace ILS.Accounts.IntegrationTests.Repositories;

[Collection("Test client collection")]
public class AccountsRepositoryIntegrationTests
{
    private readonly AccountsRepository _sut;

    public AccountsRepositoryIntegrationTests()
    {
        _sut = new AccountsRepository(TestClientFixture.ConnectionFactory);
    }
}
