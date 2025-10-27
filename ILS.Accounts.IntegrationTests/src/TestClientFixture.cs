using Flurl;
using Flurl.Http;
using IdentityModel.Client;
using ILS.ConnectionStrings.Client;
using ILS.Accounts.DomainModel.Contracts.Repositories;
using ILS.Accounts.Endpoints;
using ILS.Accounts.Repositories.DbConnections;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;

namespace ILS.Accounts.IntegrationTests;

public class TestClientFixture : IDisposable
{
    public const string AuthenticationUrlKey = "Urls:Authentication";
    public static readonly string RootUrl;
    public static readonly string AccountsEndpointsUrl;
    public static readonly string AuthenticationUrl;
    public static readonly IConfiguration Configuration;
    public static readonly IConnectionFactory ConnectionFactory;
    private static TestServer _server;

    static TestClientFixture()
    {
        var launchSettings = new ConfigurationBuilder()
            .AddJsonFile(Path.GetFullPath(@"../../../../ILS.Accounts.Endpoints/properties/launchSettings.json"), optional: false, reloadOnChange: true)
            .Build();
        RootUrl = launchSettings["iisSettings:iisExpress:applicationUrl"];
        AccountsEndpointsUrl = Url.Combine(RootUrl, "api/Accounts");

        Configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.GetFullPath(@"../../../../ILS.Accounts.Endpoints/appsettings.development.json"), optional: false, reloadOnChange: true)
            .AddJsonFile(Path.GetFullPath(@"../../../../../ApplicationConfiguration/development/configuration.json"), optional: false, reloadOnChange: true)
            .Build();
        AuthenticationUrl = Configuration[AuthenticationUrlKey];

        ConnectionFactory = new ConnectionFactory(Configuration, new ConnectionStringsClient(Configuration));
    }

    private static TokenResponse GetSecurityToken()
    {
        using (var client = new HttpClient())
        {
            var disco = client.GetDiscoveryDocumentAsync(AuthenticationUrl).SafeResult();
            return client.RequestPasswordTokenAsync(new PasswordTokenRequest
            {
                Address = disco.TokenEndpoint,
                ClientId = "ro.client",
                UserName = "8024U01",
                Password = "test12345",
                ClientSecret = "Username",
                Scope = "openid offline_access",
            }).SafeResult();
        }
    }

    private static void CreateTestServer()
    {
        if (_server == null)
        {
            _server = new TestServer(
                new WebHostBuilder()
                    .UseEnvironment("Development")
                    .ConfigureAppConfiguration((hostingContext, config) =>
                    {
                        var env = hostingContext.HostingEnvironment;
                        var configPath = Path.GetFullPath(@"../../../../ILS.Accounts.Endpoints");
                        config.SetBasePath(configPath);
                        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                        config.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: false, reloadOnChange: true);
                        config.AddJsonFile(
                            Path.GetFullPath(
                                @"../../../../../ApplicationConfiguration/development/configuration.json"),
                            optional: false, reloadOnChange: true);
                    })
                    .UseStartup<Startup>());
        }
    }

    private static IFlurlClient GetFlurlClient(string baseUrl)
    {
        return new FlurlClient(_server.CreateClient()) { BaseUrl = baseUrl };
    }


    public TokenResponse Token { get; }
    public IFlurlClient RootFlurlClient { get; }
    public IFlurlClient AccountsFlurlClient { get; }

    public TestClientFixture()
    {
        Token = GetSecurityToken();
        CreateTestServer();
        RootFlurlClient = GetFlurlClient(RootUrl);
        AccountsFlurlClient = GetFlurlClient(AccountsEndpointsUrl);
    }

    public void Dispose()
    {
        RootFlurlClient?.Dispose();
        AccountsFlurlClient?.Dispose();
        _server?.Dispose();
    }
}
