// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.SignalR.Common;
using Microsoft.Azure.SignalR.Management;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.SignalRService;
using Microsoft.Azure.WebJobs.Host.Bindings;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace SignalRServiceExtension.Tests
{
    [Collection("SignalR input binding tests")]
    public class SignalRRefreshInputBindingTests
    {
        private const string HubName = "TestHub";
        private const string HeaderName = "X-SignalR-Connection-Token";
        private const string ConnectionToken = "connection-token";
        private const string ConnectionSetting = Constants.AzureSignalRConnectionStringName;

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task BindAsync_UsesIdTokenForUserClaimsAndDeadline(bool explicitConnectionToken)
        {
            var deadline = DateTimeOffset.UtcNow.AddMinutes(30);
            var tokenExpiration = deadline.AddMinutes(30);
            var token = CreateToken(tokenExpiration,
                new Claim("deadline", deadline.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)),
                new Claim("iss", "https://issuer"),
                new Claim("sub", "verified-user"),
                new Claim("display", "verified-claim"),
                new Claim("private", "not-requested"));
            var (binding, service) = CreateBinding();
            RefreshConnectionAuthenticationOptions captured = null;
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(
                    explicitConnectionToken ? "explicit-token" : ConnectionToken,
                    It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()))
                .Callback<string, RefreshConnectionAuthenticationOptions, CancellationToken>((_, options, _) => captured = options)
                .ReturnsAsync(CreateResult());
            var attribute = new SignalRRefreshAttribute
            {
                HubName = HubName,
                ConnectionToken = explicitConnectionToken ? "explicit-token" : null,
                IdToken = token,
                AuthenticationExpiresOnClaimType = "deadline",
                ClaimTypeList = new[] { "iss", "sub", "display" },
                TokenLifetimeSeconds = 300,
            };

            var provider = await binding.BuildForTestAsync(attribute, CreateRequest());
            var info = Assert.IsType<SignalRConnectionInfo>(await provider.GetValueAsync());
            Assert.Equal("refreshed-token", info.AccessToken);
            Assert.Equal(111, info.TokenLifetimeSeconds);
            Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(deadline.ToUnixTimeSeconds()), captured.AuthenticationExpiresOn);
            Assert.Equal(TimeSpan.FromSeconds(300), captured.TokenLifetime);
            Assert.Null(captured.UserId);
            Assert.Equal(new[]
            {
                ("asrs.u.iss", "https://issuer"),
                ("sub", "verified-user"),
                ("display", "verified-claim"),
            }, captured.Claims.Select(c => (c.Type, c.Value)));
            Assert.DoesNotContain(captured.Claims, claim => claim.Type == "iss");
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task BindAsync_ForwardsClaimsAndOnlyUsesExpirationWhenConfigured(bool useExpiration)
        {
            var expiration = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds());
            DateTimeOffset? expectedDeadline = useExpiration ? expiration : null;
            var (binding, service) = CreateBinding();
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(
                    ConnectionToken,
                    It.Is<RefreshConnectionAuthenticationOptions>(options =>
                        options.AuthenticationExpiresOn == expectedDeadline &&
                        options.Claims.Any(claim => claim.Type == "display" && claim.Value == "updated")),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(CreateResult());

            var attribute = new SignalRRefreshAttribute
            {
                HubName = HubName,
                UserId = "configured-user",
                IdToken = CreateToken(expiration, new Claim("display", "updated")),
                ClaimTypeList = new[] { "display" },
            };
            if (useExpiration)
            {
                attribute.AuthenticationExpiresOnClaimType = "exp";
            }

            var provider = await binding.BuildForTestAsync(attribute, CreateRequest());
            Assert.Equal("refreshed-token", Assert.IsType<SignalRConnectionInfo>(await provider.GetValueAsync()).AccessToken);
        }

        [Fact]
        public async Task BindAsync_JsonParameter_SerializesMissingConnectionTokenResult()
        {
            var (binding, service) = CreateBinding(useJsonParameter: true);
            var request = CreateRequest();
            request.Headers.Remove(HeaderName);

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute { HubName = HubName }, request);

            var json = Newtonsoft.Json.Linq.JObject.Parse(Assert.IsType<string>(await provider.GetValueAsync()));
            Assert.Equal(400, (int)json["statusCode"]);
            Assert.Equal(Newtonsoft.Json.Linq.JTokenType.Null, json["connectionInfo"].Type);
            Assert.Equal(2, json.Count);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task BindAsync_ResultParameter_ReturnsSucceeded()
        {
            var (binding, service) = CreateBinding(useResultParameter: true);
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(ConnectionToken, It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(CreateResult());

            var provider = await binding.BuildForTestAsync(
                new SignalRRefreshAttribute { HubName = HubName, UserId = "configured-user" },
                CreateRequest());

            Assert.Equal(typeof(SignalRRefreshResult), provider.Type);
            var result = Assert.IsType<SignalRRefreshResult>(await provider.GetValueAsync());
            Assert.Equal(200, result.StatusCode);
            Assert.Equal("refreshed-token", result.ConnectionInfo.AccessToken);
        }

        [Theory]
        [InlineData(403)]
        [InlineData(404)]
        public async Task BindAsync_ResultParameter_MapsKnownServiceRejection(int expected)
        {
            var (binding, service) = CreateBinding(useResultParameter: true);
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(ConnectionToken, It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(CreateServiceRejection(expected));

            var provider = await binding.BuildForTestAsync(
                new SignalRRefreshAttribute { HubName = HubName, UserId = "configured-user" },
                CreateRequest());

            var result = Assert.IsType<SignalRRefreshResult>(await provider.GetValueAsync());
            Assert.Equal(expected, result.StatusCode);
            Assert.Null(result.ConnectionInfo);
        }

        [Theory]
        [InlineData(true, 400)]
        [InlineData(false, 401)]
        public async Task BindAsync_ResultParameter_ReportsLocalRejection(bool missingConnectionToken, int expected)
        {
            var (binding, service) = CreateBinding(useResultParameter: true);
            var request = CreateRequest();
            if (missingConnectionToken)
            {
                request.Headers.Remove(HeaderName);
            }

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute
            {
                HubName = HubName,
                UserId = "configured-user",
                IdToken = missingConnectionToken ? CreateToken(DateTimeOffset.UtcNow.AddHours(1)) : null,
                AuthenticationExpiresOnClaimType = "exp",
            }, request);

            var result = Assert.IsType<SignalRRefreshResult>(await provider.GetValueAsync());
            Assert.Equal(expected, result.StatusCode);
            Assert.Null(result.ConnectionInfo);
            service.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public async Task BindAsync_ResultParameter_RejectsMalformedIdToken(bool configureDeadline, bool projectClaims)
        {
            var (binding, service) = CreateBinding(useResultParameter: true);

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute
            {
                HubName = HubName,
                UserId = "configured-user",
                IdToken = "not-a-jwt",
                AuthenticationExpiresOnClaimType = configureDeadline ? "exp" : null,
                ClaimTypeList = projectClaims ? new[] { "sub" } : null,
            }, CreateRequest());

            var result = Assert.IsType<SignalRRefreshResult>(await provider.GetValueAsync());
            Assert.Equal(401, result.StatusCode);
            Assert.Null(result.ConnectionInfo);
            service.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task BindAsync_MissingOrBlankUserId_ForwardsNameIdentifierForServiceValidation(string userId)
        {
            var (binding, service) = CreateBinding(useResultParameter: true);
            RefreshConnectionAuthenticationOptions captured = null;
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(ConnectionToken, It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()))
                .Callback<string, RefreshConnectionAuthenticationOptions, CancellationToken>((_, options, _) => captured = options)
                .ThrowsAsync(new AzureSignalRConnectionUserMismatchException("Service rejected the refresh."));

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute
            {
                HubName = HubName,
                UserId = userId,
                IdToken = CreateToken(DateTimeOffset.UtcNow.AddHours(1), new Claim(ClaimTypes.NameIdentifier, "configured-user")),
                ClaimTypeList = new[] { ClaimTypes.NameIdentifier },
            }, CreateRequest());

            var result = Assert.IsType<SignalRRefreshResult>(await provider.GetValueAsync());
            Assert.Equal(403, result.StatusCode);
            Assert.Null(result.ConnectionInfo);
            Assert.NotNull(captured);
            Assert.Null(captured.UserId);
            var claim = Assert.Single(captured.Claims);
            Assert.Equal(ClaimTypes.NameIdentifier, claim.Type);
            Assert.Equal("configured-user", claim.Value);
        }

        [Fact]
        public async Task BindAsync_ExplicitUserIdIsForwardedForSameUserCheck()
        {
            var (binding, service) = CreateBinding();
            RefreshConnectionAuthenticationOptions captured = null;
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(ConnectionToken, It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()))
                .Callback<string, RefreshConnectionAuthenticationOptions, CancellationToken>((_, options, _) => captured = options)
                .ReturnsAsync(CreateResult());

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute
            {
                HubName = HubName,
                UserId = "configured-user",
            }, CreateRequest());

            Assert.IsType<SignalRConnectionInfo>(await provider.GetValueAsync());
            Assert.Equal("configured-user", captured.UserId);
            Assert.Empty(captured.Claims);
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("", null)]
        [InlineData(" ", null)]
        [InlineData(ConnectionToken, "")]
        [InlineData(ConnectionToken, " ")]
        public async Task BindAsync_MissingOrBlankConnectionToken_DoesNotRefresh(string header, string configuredToken)
        {
            var (binding, service) = CreateBinding();
            var request = CreateRequest();
            request.Headers.Remove(HeaderName);
            if (header != null)
            {
                request.Headers[HeaderName] = header;
            }
            request.QueryString = new QueryString("?id=query-token");

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute
            {
                HubName = HubName,
                ConnectionToken = configuredToken,
                IdToken = CreateToken(DateTimeOffset.UtcNow.AddHours(1)),
            }, request);

            Assert.Null(await provider.GetValueAsync());
            service.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("missing-token")]
        [InlineData("missing-claim")]
        [InlineData("malformed-claim")]
        [InlineData("expired")]
        [InlineData("duplicate-claim")]
        public async Task BindAsync_InvalidDeadlineClaim_DoesNotCallSignalR(string failure)
        {
            var expiration = failure == "expired" ? DateTimeOffset.UtcNow.AddHours(-1) : DateTimeOffset.UtcNow.AddHours(1);
            var claims = new List<Claim>();
            if (failure != "missing-claim")
            {
                claims.Add(new Claim("deadline", failure == "malformed-claim" ? "invalid" : expiration.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)));
            }
            if (failure == "duplicate-claim")
            {
                claims.Add(new Claim("deadline", expiration.AddMinutes(-1).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)));
            }
            var (binding, service) = CreateBinding();
            var attribute = new SignalRRefreshAttribute
            {
                HubName = HubName,
                UserId = "configured-user",
                IdToken = failure == "missing-token" ? null : CreateToken(expiration, claims.ToArray()),
                AuthenticationExpiresOnClaimType = "deadline",
            };

            await Assert.ThrowsAnyAsync<Exception>(() => binding.BuildForTestAsync(attribute, CreateRequest()));
            service.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(403)]
        [InlineData(404)]
        public async Task BindAsync_ConnectionInfoParameter_PropagatesKnownServiceRejection(int status)
        {
            await AssertServiceFailurePropagatesAsync(false, CreateServiceRejection(status));
        }

        [Fact]
        public async Task BindAsync_ResultParameter_PropagatesUnrecognizedServiceFailure()
        {
            await AssertServiceFailurePropagatesAsync(true,
                new AzureSignalRException("The refreshed token resolves to a different user (ConnectionUserMismatch)."));
        }

        private static AzureSignalRException CreateServiceRejection(int status) => status switch
        {
            403 => new AzureSignalRConnectionUserMismatchException("Service rejected the refresh."),
            404 => new AzureSignalRConnectionNotFoundException("Service rejected the refresh."),
            _ => throw new ArgumentOutOfRangeException(nameof(status)),
        };

        private async Task AssertServiceFailurePropagatesAsync(bool useResultParameter, AzureSignalRException failure)
        {
            var (binding, service) = CreateBinding(useResultParameter: useResultParameter);
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(ConnectionToken, It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(failure);

            var thrown = await Assert.ThrowsAnyAsync<AzureSignalRException>(() => binding.BuildForTestAsync(
                new SignalRRefreshAttribute { HubName = HubName, UserId = "configured-user" },
                CreateRequest()));

            Assert.Same(failure, thrown);
        }

        [Fact]
        public async Task BindAsync_WithoutHttpRequestOrConnectionToken_ReturnsBadRequest()
        {
            var (binding, service) = CreateBinding(useResultParameter: true);

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute { HubName = HubName }, null);

            var result = Assert.IsType<SignalRRefreshResult>(await provider.GetValueAsync());
            Assert.Equal(400, result.StatusCode);
            Assert.Null(result.ConnectionInfo);
            service.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task BindAsync_WithExplicitConnectionToken_WithoutHttpRequest_Refreshes()
        {
            var (binding, service) = CreateBinding(useResultParameter: true);
            service.Setup(c => c.RefreshConnectionAuthenticationAsync(
                    "explicit-token",
                    It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(CreateResult());

            var provider = await binding.BuildForTestAsync(new SignalRRefreshAttribute
            {
                HubName = HubName,
                ConnectionToken = "explicit-token",
                UserId = "configured-user",
            }, null);

            var result = Assert.IsType<SignalRRefreshResult>(await provider.GetValueAsync());
            Assert.Equal(200, result.StatusCode);
            Assert.Equal("refreshed-token", result.ConnectionInfo.AccessToken);
            service.Verify(c => c.RefreshConnectionAuthenticationAsync(
                "explicit-token", It.IsAny<RefreshConnectionAuthenticationOptions>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        private static string CreateToken(DateTimeOffset expiration, params Claim[] claims) =>
            new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(claims: claims, expires: expiration.UtcDateTime));

        private static HttpRequest CreateRequest()
        {
            var request = new DefaultHttpContext().Request;
            request.Headers[HeaderName] = ConnectionToken;
            return request;
        }

        private static RefreshConnectionAuthenticationResult CreateResult() =>
            (RefreshConnectionAuthenticationResult)Activator.CreateInstance(
                typeof(RefreshConnectionAuthenticationResult), BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null, args: new object[] { "refreshed-token", 111 }, culture: null);

        private static (TestableRefreshBinding Binding, Mock<ServiceHubContext> Service) CreateBinding(bool useResultParameter = false, bool useJsonParameter = false)
        {
            var service = new Mock<ServiceHubContext>(MockBehavior.Strict);
            StaticServiceHubContextStore.ServiceManagerStore = Mock.Of<IServiceManagerStore>(s =>
                s.GetOrAddByConnectionStringKey(It.IsAny<string>()).GetAsync(It.IsAny<string>())
                    == new ValueTask<IServiceHubContext>(service.Object));
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string>
            {
                [ConnectionSetting] = "Endpoint=http://localhost;AccessKey=ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789;Version=1.0;",
            }).Build();
            var method = useJsonParameter ? nameof(ParameterHolder.RefreshJson) :
                useResultParameter ? nameof(ParameterHolder.RefreshResult) : nameof(ParameterHolder.Refresh);
            var parameter = typeof(ParameterHolder).GetMethod(method).GetParameters()[0];
            var context = new BindingProviderContext(parameter,
                new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase) { ["Headers"] = typeof(IDictionary<string, string>) }, CancellationToken.None);
            return (new TestableRefreshBinding(context, configuration, Mock.Of<INameResolver>()), service);
        }

        private static class ParameterHolder
        {
            public static void Refresh([SignalRRefresh(HubName = HubName)] SignalRConnectionInfo info) { }
            public static void RefreshResult([SignalRRefresh(HubName = HubName)] SignalRRefreshResult result) { }
            public static void RefreshJson([SignalRRefresh(HubName = HubName)] string result) { }
        }

        private sealed class TestableRefreshBinding : SignalRRefreshInputBinding
        {
            public TestableRefreshBinding(BindingProviderContext context, IConfiguration configuration, INameResolver nameResolver)
                : base(context, configuration, nameResolver) { }

            public Task<IValueProvider> BuildForTestAsync(SignalRRefreshAttribute attribute, HttpRequest request)
            {
                var bindingData = new Dictionary<string, object>();
                if (request != null)
                {
                    bindingData["$request"] = request;
                }

                return BuildAsync(attribute, bindingData);
            }
        }
    }
}
