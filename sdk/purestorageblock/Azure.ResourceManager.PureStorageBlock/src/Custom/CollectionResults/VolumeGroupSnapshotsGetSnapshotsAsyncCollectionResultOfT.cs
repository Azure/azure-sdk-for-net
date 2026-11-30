// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.PureStorageBlock.Models;

namespace Azure.ResourceManager.PureStorageBlock
{
    // Custom offset-based AsyncPageable implementation for POST getSnapshots, which uses skip/top
    // and totalCount instead of a server-issued nextLink.
    internal partial class VolumeGroupSnapshotsGetSnapshotsAsyncCollectionResultOfT : AsyncPageable<VolumeGroupSnapshotData>
    {
        private readonly VolumeGroupSnapshots _client;
        private readonly Guid _subscriptionId;
        private readonly string _resourceGroupName;
        private readonly string _storagePoolName;
        private readonly string _volumeGroupName;
        private readonly PureStorageBlockVolumeGroupSnapshotListContent _content;
        private readonly RequestContext _context;
        private readonly string _diagnosticScope;

        /// <summary> Initializes a new instance of VolumeGroupSnapshotsGetSnapshotsAsyncCollectionResultOfT. </summary>
        public VolumeGroupSnapshotsGetSnapshotsAsyncCollectionResultOfT(
            VolumeGroupSnapshots client,
            Guid subscriptionId,
            string resourceGroupName,
            string storagePoolName,
            string volumeGroupName,
            PureStorageBlockVolumeGroupSnapshotListContent content,
            RequestContext context,
            string diagnosticScope) : base(context?.CancellationToken ?? default)
        {
            _client = client;
            _subscriptionId = subscriptionId;
            _resourceGroupName = resourceGroupName;
            _storagePoolName = storagePoolName;
            _volumeGroupName = volumeGroupName;
            _content = content;
            _context = context;
            _diagnosticScope = diagnosticScope;
        }

        /// <summary> Gets the pages of VolumeGroupSnapshotsGetSnapshotsAsyncCollectionResultOfT as an enumerable collection. </summary>
        /// <param name="continuationToken"> A continuation token indicating where to resume paging. </param>
        /// <param name="pageSizeHint"> The number of items per page. </param>
        /// <returns> The pages of VolumeGroupSnapshotsGetSnapshotsAsyncCollectionResultOfT as an enumerable collection. </returns>
        public override IAsyncEnumerable<Page<VolumeGroupSnapshotData>> AsPages(string continuationToken, int? pageSizeHint)
        {
            int initialSkip = ParseContinuationToken(continuationToken);
            return AsPagesAsync(continuationToken is null, initialSkip, pageSizeHint, _context?.CancellationToken ?? default);
        }

        private int ParseContinuationToken(string continuationToken)
        {
            if (continuationToken is null)
            {
                return _content.Skip ?? 0;
            }

            if (!int.TryParse(continuationToken, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedSkip) || parsedSkip < 0)
            {
                throw new ArgumentException($"Invalid continuation token '{continuationToken}'. Expected a non-negative integer offset.", nameof(continuationToken));
            }

            return parsedSkip;
        }

        private async IAsyncEnumerable<Page<VolumeGroupSnapshotData>> AsPagesAsync(
            bool isNullContinuationToken,
            int initialSkip,
            int? pageSizeHint,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            CancellationToken contextToken = _context?.CancellationToken ?? default;
            using CancellationTokenSource linkedCts = cancellationToken.CanBeCanceled && contextToken.CanBeCanceled && cancellationToken != contextToken
                ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, contextToken)
                : null;
            CancellationToken effectiveCancellationToken = linkedCts?.Token ?? (cancellationToken.CanBeCanceled ? cancellationToken : contextToken);

            int currentSkip = initialSkip;
            int? pageSize = pageSizeHint ?? _content.Top;
            bool isFirstPage = true;

            while (true)
            {
                PureStorageBlockVolumeGroupSnapshotListContent requestContent = new PureStorageBlockVolumeGroupSnapshotListContent
                {
                    Filter = _content.Filter,
                    OrderBy = _content.OrderBy,
                    Top = pageSize,
                    Skip = isFirstPage && isNullContinuationToken ? _content.Skip : currentSkip
                };
                isFirstPage = false;

                Response response = await GetNextResponseAsync(requestContent, effectiveCancellationToken).ConfigureAwait(false);
                if (response is null)
                {
                    yield break;
                }

                VolumeGroupSnapshotPostListResult result = VolumeGroupSnapshotPostListResult.FromResponse(response);
                IReadOnlyList<VolumeGroupSnapshotData> items = (IReadOnlyList<VolumeGroupSnapshotData>)result.Value ?? Array.Empty<VolumeGroupSnapshotData>();

                string nextToken;
                int nextSkip = currentSkip;
                if (items.Count == 0)
                {
                    nextToken = null;
                }
                else
                {
                    nextSkip = currentSkip + items.Count;
                    if (result.TotalCount.HasValue)
                    {
                        nextToken = nextSkip < result.TotalCount.Value ? nextSkip.ToString(CultureInfo.InvariantCulture) : null;
                    }
                    else if (pageSize.HasValue && pageSize.Value > 0 && items.Count >= pageSize.Value)
                    {
                        nextToken = nextSkip.ToString(CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        nextToken = null;
                    }
                }

                yield return Page<VolumeGroupSnapshotData>.FromValues(items, nextToken, response);

                if (nextToken is null)
                {
                    yield break;
                }

                currentSkip = nextSkip;
            }
        }

        private async ValueTask<Response> GetNextResponseAsync(PureStorageBlockVolumeGroupSnapshotListContent requestContent, CancellationToken cancellationToken)
        {
            using HttpMessage message = _client.CreateGetSnapshotsRequest(
                _subscriptionId,
                _resourceGroupName,
                _storagePoolName,
                _volumeGroupName,
                PureStorageBlockVolumeGroupSnapshotListContent.ToRequestContent(requestContent),
                _context);
            using DiagnosticScope scope = _client.ClientDiagnostics.CreateScope(_diagnosticScope);
            scope.Start();
            try
            {
                ErrorOptions errorOptions = _context?.ErrorOptions ?? ErrorOptions.Default;
                await _client.Pipeline.SendAsync(message, cancellationToken).ConfigureAwait(false);
                if (message.Response.IsError && (errorOptions & ErrorOptions.NoThrow) != ErrorOptions.NoThrow)
                {
                    throw new RequestFailedException(message.Response);
                }
                return message.Response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
