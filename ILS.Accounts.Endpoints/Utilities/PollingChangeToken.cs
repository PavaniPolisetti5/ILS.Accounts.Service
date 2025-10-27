using Microsoft.Extensions.Primitives;
using System;
using System.Diagnostics.CodeAnalysis;

namespace ILS.Accounts.Endpoints.Utilities;

/// <summary>
/// Represents a change token that integrates polling-based change detection.
/// This token is used to signal when a change
/// has occurred in the monitored file.
/// </summary>
[ExcludeFromCodeCoverage]
public class PollingChangeToken : IChangeToken
{
    private readonly IChangeToken _token;
    private readonly TimeSpan _pollingInterval;
    private readonly System.Threading.Timer _timer;
    private bool _hasChanged;

    public PollingChangeToken(IChangeToken token, TimeSpan pollingInterval)
    {
        _token = token;
        _pollingInterval = pollingInterval;
        _timer = new System.Threading.Timer(_ =>
        {
            _hasChanged = true;
            _timer.Change(-1, -1); // Disable the timer after it has fired once
        }, null, _pollingInterval, _pollingInterval);
    }

    public bool HasChanged => _hasChanged || _token.HasChanged;

    public bool ActiveChangeCallbacks => false;

    public IDisposable RegisterChangeCallback(Action<object> callback, object state)
    {
        return _token.RegisterChangeCallback(callback, state);
    }


}
