// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

/// <summary>Observes an admitted throughput replacement. The poller retains no native handles and does not resubmit the write.</summary>
/// <remarks>Cancellation, timeouts, and transient read failures leave the poller resumable. Stopping polling does not cancel the service-side replacement.</remarks>
public sealed class CosmosThroughputPoller
{
    private readonly Func<CancellationToken, Task<CosmosThroughputResponse>> _read;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private CosmosThroughputResponse _latest;
    private ExceptionDispatchInfo _failure;
    private volatile bool _completed;

    internal CosmosThroughputPoller(CosmosThroughputResponse initial, Func<CancellationToken, Task<CosmosThroughputResponse>> read) =>
        (_latest, _read, _completed) = (initial, read, !initial.Pending);

    /// <summary>True after observing either terminal success or terminal failure.</summary>
    public bool HasCompleted => _completed;

    /// <summary>Returns the terminal result, rethrows the terminal failure, or throws <see cref="InvalidOperationException"/> if still pending.</summary>
    public CosmosThroughputResponse Result
    {
        get
        {
            if (!_completed) throw new InvalidOperationException("The throughput replacement is pending.");
            _failure?.Throw();
            return _latest;
        }
    }

    /// <summary>Reads the same offer by ID once. Concurrent polls are serialized; a completed poller makes no further requests.</summary>
    public async Task<CosmosThroughputResponse> PollAsync(CancellationToken cancellationToken = default)
    {
        if (_completed) return Result;
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_completed) return Result;
            try
            {
                var response = await _read(cancellationToken).ConfigureAwait(false);
                _latest = response.WithCharge(_latest.RequestCharge + response.RequestCharge);
                _completed = !response.Pending;
                return _latest;
            }
            catch (Exception ex)
            {
                double charge = ThroughputAccounting.Include(ex, _latest.Metadata, _latest.RequestCharge);
                _latest = _latest.WithCharge(charge);
                if (!CanResume(ex))
                {
                    _failure = ExceptionDispatchInfo.Capture(ex);
                    _completed = true;
                }
                throw;
            }
        }
        finally { _gate.Release(); }
    }

    /// <summary>Waits between polls until completion. Null or zero selects five seconds; negative intervals are invalid.</summary>
    /// <remarks>A transient exception is reported to the caller, who may resume polling the same instance.</remarks>
    public async Task<CosmosThroughputResponse> PollUntilDoneAsync(TimeSpan? frequency = null, CancellationToken cancellationToken = default)
    {
        TimeSpan delay = frequency.GetValueOrDefault();
        ArgumentOutOfRangeException.ThrowIfLessThan(delay, TimeSpan.Zero);
        if (delay == TimeSpan.Zero) delay = TimeSpan.FromSeconds(5);
        while (!_completed)
        {
            try { await Task.Delay(delay, cancellationToken).ConfigureAwait(false); }
            catch (OperationCanceledException ex)
            {
                var latest = Volatile.Read(ref _latest);
                ThroughputAccounting.Include(ex, latest.Metadata, latest.RequestCharge);
                throw;
            }
            await PollAsync(cancellationToken).ConfigureAwait(false);
        }
        return Result;
    }

    private static bool CanResume(Exception error) => error switch
    {
        OperationCanceledException or TimeoutException => true,
        HttpRequestException http => !http.StatusCode.HasValue || TransientStatus((int)http.StatusCode.Value),
        NativeOperationException native => TransientStatus(native.HttpStatusCode) || native.SubStatusCode is 20003 or 20008 or >= 20010 and <= 20015,
        RequestFailedException service => TransientStatus(service.Status),
        _ => false,
    };

    private static bool TransientStatus(int status) => status is 408 or 429 or 500 or 502 or 503 or 504;
}