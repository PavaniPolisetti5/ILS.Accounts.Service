using ILS.Accounts.Endpoints.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using System;
using System.Diagnostics.CodeAnalysis;

namespace ILS.Accounts.Endpoints.Extensions;

[ExcludeFromCodeCoverage]
public static class ConfigurationBuilderExtensions
{
    public static IConfigurationBuilder AddJsonFileWithPolling(this IConfigurationBuilder builder, string currentDirectory, string path, bool optional, bool reloadOnChange, TimeSpan pollingInterval)
    {
        var fileProvider = new PhysicalFileProvider(currentDirectory);
        var pollingProvider = new PollingFileProvider(fileProvider, pollingInterval);

        builder.AddJsonFile(source =>
        {
            source.FileProvider = pollingProvider;
            source.Path = path;
            source.Optional = optional;
            source.ReloadOnChange = reloadOnChange;
        });

        return builder;

    }
}

