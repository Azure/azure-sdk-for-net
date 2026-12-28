// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Storage.Blobs.Models
{
    /// <summary>
    /// Acquires and stores session tokens used to authenticate eligible blob requests.
    /// <para>
    /// A <see cref="SessionCache"/> stores sessions and acquires new ones as needed.
    /// It can be shared across multiple clients (via
    /// <see cref="SessionOptions.SessionCache"/>) so that independently created clients
    /// reuse a single cache instead of each creating their own, avoiding redundant
    /// create-session requests.
    /// </para>
    /// <para>
    /// Use <see cref="TokenCredentialSessionCache"/> for token-credential based sessions.
    /// </para>
    /// </summary>
    public abstract class SessionCache
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SessionCache"/> class.
        /// </summary>
        private protected SessionCache()
        {
        }

        /// <summary>
        /// Returns a cached session token scoped to the given resource, acquiring one on
        /// first access. Callers must only pass resources that are eligible for session
        /// authentication; eligibility is not checked here.
        /// </summary>
        /// <returns>
        /// The session token. When <see cref="SessionTokenInfo.IsFallbackToBearer"/> is true,
        /// session acquisition is in a fallback cooldown and the caller should use bearer
        /// authentication.
        /// </returns>
        internal abstract ValueTask<SessionTokenInfo> GetSessionAsync(
            SessionContext context, bool async, CancellationToken cancellationToken);

        /// <summary>
        /// Invalidates the cached session scoped to the given resource, but only if the cache
        /// still holds <paramref name="current"/> (avoids clobbering a newer, concurrently
        /// refreshed value). The next request re-acquires a fresh session.
        /// </summary>
        internal abstract void InvalidateSession(SessionContext context, SessionTokenInfo current);

        /// <summary>
        /// Cached session token information returned by the Create Session API, or a
        /// fallback-to-bearer sentinel when a session could not be acquired due to a
        /// fallback-eligible error.
        /// </summary>
        internal readonly struct SessionTokenInfo : IExpiringValue, IEquatable<SessionTokenInfo>
        {
            public string SessionToken { get; }
            public string SessionKey { get; }
            public DateTimeOffset ExpiresOn { get; }
            public DateTimeOffset RefreshOn { get; }

            /// <summary>
            /// When true, this instance is a sentinel indicating that callers
            /// should fall back to bearer authentication for the duration of the cached
            /// entry. <see cref="SessionToken"/> and <see cref="SessionKey"/> are null
            /// in this state and must not be used to sign requests.
            /// </summary>
            public bool IsFallbackToBearer { get; }

            public SessionTokenInfo(
                string sessionToken,
                string sessionKey,
                DateTimeOffset expiresOn,
                DateTimeOffset refreshOn,
                bool isFallbackToBearer)
            {
                SessionToken = sessionToken;
                SessionKey = sessionKey;
                ExpiresOn = expiresOn;
                RefreshOn = refreshOn;
                IsFallbackToBearer = isFallbackToBearer;
            }

            /// <summary>
            /// Creates a sentinel value that signals callers to fall back to bearer
            /// authentication. The sentinel is treated as a normal cached value by
            /// <see cref="AutoRefreshingCache{TValue}"/> and expires after
            /// <paramref name="cooldown"/>. It intentionally has no refresh buffer
            /// (<see cref="RefreshOn"/> equals <see cref="ExpiresOn"/>) so the fallback is
            /// honored for the full cooldown with no early background re-acquisition; a
            /// single foreground re-acquire occurs at expiry.
            /// </summary>
            public static SessionTokenInfo CreateFallbackToBearer(TimeSpan cooldown)
            {
                DateTimeOffset expiresOn = DateTimeOffset.UtcNow + cooldown;
                return new SessionTokenInfo(
                    sessionToken: null,
                    sessionKey: null,
                    expiresOn: expiresOn,
                    refreshOn: expiresOn,
                    isFallbackToBearer: true);
            }

            public IExpiringValue WithRefreshOn(DateTimeOffset refreshOn) =>
                new SessionTokenInfo(SessionToken, SessionKey, ExpiresOn, refreshOn, IsFallbackToBearer);

            public bool Equals(SessionTokenInfo other) =>
                string.Equals(SessionToken, other.SessionToken);
        }
    }
}
