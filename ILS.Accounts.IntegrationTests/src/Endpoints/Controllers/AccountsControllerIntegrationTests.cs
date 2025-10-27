using System;
using System.Collections.Generic;
using Flurl.Http;
using ILS.Accounts.DomainModel;
using Shouldly;
using System.Net;
using FizzWare.NBuilder;
using FizzWare.NBuilder.Generators;
using Xunit;
using System.Net.Http;

namespace ILS.Accounts.IntegrationTests.Endpoints.Controllers;

[Collection("Test client collection")]
public class AccountsControllerIntegrationTests
{
    public AccountsControllerIntegrationTests(TestClientFixture testClientFixture)
    {
        _testClientFixture = testClientFixture;
    }

    private readonly TestClientFixture _testClientFixture;

    [Fact]
    public void Get_ShouldReturnCorrectValue()
    {
        //Arrange

        //Act
        var actual = _testClientFixture.AccountsFlurlClient.Request("")
            .WithOAuthBearerToken(_testClientFixture.Token.AccessToken)
            .GetJsonAsync<List<string>>()
            .SafeResult();

        //Assert
        actual.ShouldNotBeNull();
    }

    [Fact]
    public void Get_WithNoToken_ShouldReturnUnauthorized()
    {
        //Arrange
        var errorOccured = false;

        //Act
        _ = _testClientFixture.AccountsFlurlClient.Request("")
            .OnError(CheckError)
            .GetJsonAsync<List<string>>()
            .SafeResult();

        //Assert
        void CheckError(FlurlCall call)
        {
            errorOccured = true;
            call.ExceptionHandled = true;
            call.Response.StatusCode.ShouldBe((int)HttpStatusCode.Unauthorized);
        }

        //Check to make sure we did, in fact, get an exception.  The call did not work.
        errorOccured.ShouldBeTrue();
    }
}
