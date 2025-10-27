using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;
using System;

namespace ILS.Accounts.Endpoints.Utilities;

/// <summary>
/// Represents a custom file provider designed to detect file changes using polling.
/// This implementation enables the monitoring of files and the triggering of change events
/// based on a specified polling interval.
/// </summary>
[ExcludeFromCodeCoverage]
public class PollingFileProvider : IFileProvider
{
    private readonly IFileProvider _provider;
    private readonly TimeSpan _pollingInterval;

    public PollingFileProvider(IFileProvider provider, TimeSpan pollingInterval)
    {
        _provider = provider;
        _pollingInterval = pollingInterval;
    }

    public IDirectoryContents GetDirectoryContents(string subpath)
    {
        return _provider.GetDirectoryContents(subpath);
    }

    public IFileInfo GetFileInfo(string subpath)
    {
        return _provider.GetFileInfo(subpath);
    }

    public IChangeToken Watch(string filter)
    {
        return new PollingChangeToken(_provider.Watch(filter), _pollingInterval);
    }

}
