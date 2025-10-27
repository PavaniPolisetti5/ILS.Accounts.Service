using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Diagnostics.CodeAnalysis;
using System;
using ILS.Accounts.Endpoints.Extensions;

namespace ILS.Accounts.Endpoints;

//Excluded because app entry point and WebHost builder behavior is handled in the TestClientFixture
[ExcludeFromCodeCoverage]
public class Program
{
    public static void Main(string[] args)
    {
        CreateWebHostBuilder(args).Build().Run();
    }

    public static IWebHostBuilder CreateWebHostBuilder(string[] args)
    {
        return WebHost.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                var env = hostingContext.HostingEnvironment;
                const string externalApplicationConfigurationRootPath = @"/devops/applicationConfiguration";
                var pollingInterval = TimeSpan.FromDays(7); // Adjust polling interval as needed
                var currentDirectory = Directory.GetCurrentDirectory();
                config.SetBasePath(Directory.GetCurrentDirectory())
                      .AddJsonFileWithPolling(currentDirectory, "appsettings.json", optional: false, reloadOnChange: true, pollingInterval: pollingInterval)
                      .AddJsonFileWithPolling(currentDirectory, $"appsettings.{env.EnvironmentName}.json", optional: false, reloadOnChange: true, pollingInterval: pollingInterval)
                      .AddJsonFileWithPolling(Directory.GetDirectoryRoot(AppContext.BaseDirectory),
                          Path.Combine(externalApplicationConfigurationRootPath, $@"{env.EnvironmentName}/configuration.json"),
                          optional: false, reloadOnChange: true, pollingInterval: pollingInterval);
                Console.WriteLine("Configuration loaded/reloaded at: " + DateTime.Now);
            })
            .UseStartup<Startup>();
    }
}
