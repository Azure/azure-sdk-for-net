// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.ClientModel.Internal;

/// <summary>
/// Read-only Stream that will throw a <see cref="OperationCanceledException"/> if it has to wait longer than a configurable timeout to read more data
/// </summary>
internal class ReadTimeoutStream : Stream
{
    private readonly Stream _stream;
    private TimeSpan _readTimeout;
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    public ReadTimeoutStream(Stream stream, TimeSpan readTimeout)
    {
        _stream = stream;
        _readTimeout = readTimeout;

        UpdateReadTimeout();
        _cancellationTokenSource.Token.Register(static state => ((ReadTimeoutStream)state!).DisposeStream(), this);
    }

    public override bool CanRead => _stream.CanRead;

    public override bool CanSeek => _stream.CanSeek;

    public override bool CanWrite => false;

    public override long Length => _stream.Length;

    public override long Position
    {
        get => _stream.Position;
        set => _stream.Position = value;
    }

    public override int ReadTimeout
    {
        get => (int)_readTimeout.TotalMilliseconds;
        set
        {
            _readTimeout = TimeSpan.FromMilliseconds(value);
            UpdateReadTimeout();
        }
    }

    public override void Close()
        => _stream.Close();

    public override void Flush()
    {
        // Flush is allowed on read-only stream
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        CancellationTokenSource source = StartTimeout(default, out bool dispose);
        int read;
        try
        {
            read = _stream.Read(buffer, offset, count);
        }
        // We dispose stream on timeout so catch and check if cancellation token was cancelled
        catch (IOException ex)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(default, source.Token, ex, _readTimeout);
            throw;
        }
        // We dispose stream on timeout so catch and check if cancellation token was cancelled
        catch (ObjectDisposedException ex)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(default, source.Token, ex, _readTimeout);
            throw;
        }
        catch (OperationCanceledException ex)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(default, source.Token, ex, _readTimeout);
            throw;
        }
        finally
        {
            StopTimeout(source, dispose);
        }

        if (_cancellationTokenSource.IsCancellationRequested)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(default, _cancellationTokenSource.Token, null, _readTimeout);
        }

        return read;
    }

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        CancellationTokenSource source = StartTimeout(cancellationToken, out bool dispose);
        int read;
        try
        {
#pragma warning disable CA1835 // ReadAsync(Memory<>) overload is not available in all targets
            read = await _stream.ReadAsync(buffer, offset, count, source.Token).ConfigureAwait(false);
#pragma warning restore // ReadAsync(Memory<>) overload is not available in all targets
        }
        // We dispose stream on timeout so catch and check if cancellation token was cancelled
        catch (IOException ex)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(cancellationToken, source.Token, ex, _readTimeout);
            throw;
        }
        // We dispose stream on timeout so catch and check if cancellation token was cancelled
        catch (ObjectDisposedException ex)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(cancellationToken, source.Token, ex, _readTimeout);
            throw;
        }
        catch (OperationCanceledException ex)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(cancellationToken, source.Token, ex, _readTimeout);
            throw;
        }
        finally
        {
            StopTimeout(source, dispose);
        }

        if (_cancellationTokenSource.IsCancellationRequested)
        {
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(cancellationToken, _cancellationTokenSource.Token, null, _readTimeout);
        }

        return read;
    }

    public override long Seek(long offset, SeekOrigin origin)
        => _stream.Seek(offset, origin);

    public override void SetLength(long value)
        => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count)
        => throw new NotSupportedException();

    private CancellationTokenSource StartTimeout(CancellationToken additionalToken, out bool dispose)
    {
        if (_cancellationTokenSource.IsCancellationRequested)
        {
            // Only the read timeout cancels this source, and it always disposes _stream.
            CancellationHelper.ThrowIfCancellationRequestedOrTimeout(
                additionalToken, _cancellationTokenSource.Token, null, _readTimeout);
        }

        CancellationTokenSource source;
        if (additionalToken.CanBeCanceled)
        {
            source = CancellationTokenSource.CreateLinkedTokenSource(additionalToken, _cancellationTokenSource.Token);
            dispose = true;
        }
        else
        {
            source = _cancellationTokenSource;
            dispose = false;
        }

        _cancellationTokenSource.CancelAfter(_readTimeout);

        return source;
    }

    private void StopTimeout(CancellationTokenSource source, bool dispose)
    {
        _cancellationTokenSource.CancelAfter(Timeout.InfiniteTimeSpan);
        if (dispose)
        {
            source.Dispose();
        }
    }

    private void UpdateReadTimeout()
    {
        try
        {
            if (_stream.CanTimeout)
            {
                _stream.ReadTimeout = (int)_readTimeout.TotalMilliseconds;
            }
        }
        catch
        {
            // ignore
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        _stream.Dispose();
        _cancellationTokenSource.Dispose();
    }

    private void DisposeStream()
    {
        _stream.Dispose();
    }
}
