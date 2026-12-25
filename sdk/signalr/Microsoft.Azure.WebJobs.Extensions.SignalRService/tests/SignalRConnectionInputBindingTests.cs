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
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.Azure.SignalR.Management;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.SignalRService;
using Microsoft.Azure.WebJobs.Host.Bindings;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using SecurityTokenValidationException = Microsoft.IdentityModel.Tokens.SecurityTokenValidationException;

namespace SignalRServiceExtension.Tests
{
    [Collection("SignalR input binding tests")]
    public class SignalRConnectionInputBindingTests
    {
        private const string HttpRequestName = "$request";
        private const string ConnectionStringSetting = Constants.AzureSignalRConnectionStringName;
        private const string HubName = "TestHub";
        private const string ConnectionString = "Endpoint=http://localhost;AccessKey=ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789;Version=1.0;";

        private static readonly string IdToken = new JwtSecurityTokenHandler().WriteToken(
            new JwtSecurityToken(claims: new[]
            {
                new Claim("name", "John Doe"),
                new Claim("iat", "1516239022"),
            }));

        private static class ParameterHolder
        {
            public static void Method([SignalRConnectionInfo(HubName = HubName)] SignalRConnectionInfo info)
            {
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task BuildAsync_ExplicitDeadline_ForwardsDeadlineWithOrWithoutValidator(bool useValidator)
        {
            var expected = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds());
            var (binding, capturedOptions) = CreateBinding(null, useValidator);
            var attr = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                ConnectionStringSetting = ConnectionStringSetting,
                CloseOnAuthenticationExpiration = true,
                IdToken = CreateDeadlineToken(expected),
                AuthenticationExpiresOnClaimType = "deadline",
            };

            var provider = await binding.InvokeBuildAsync(attr, CreateBindingData());

            Assert.IsType<SignalRConnectionInfo>(await provider.GetValueAsync());
            Assert.Equal(expected, capturedOptions.Value.AuthenticationExpiresOn);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task BuildAsync_RefreshEnabled_ForwardsOptionsAndReturnsEffectiveLifetime(bool useValidator)
        {
            const int requestedLifetimeSeconds = 300;
            const int effectiveLifetimeSeconds = 111;
            var expected = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds());
            var negotiationResult = (NegotiationResult)Activator.CreateInstance(
                typeof(NegotiationResult),
                BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null,
                args: new object[] { "https://example.test/client", "access-token", effectiveLifetimeSeconds },
                culture: null);
            var (binding, capturedOptions) = CreateBinding(null, useValidator, negotiationResult);
            var attr = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                ConnectionStringSetting = ConnectionStringSetting,
                EnableAuthenticationRefresh = true,
                TokenLifetimeSeconds = requestedLifetimeSeconds,
                IdToken = CreateDeadlineToken(expected),
                AuthenticationExpiresOnClaimType = "deadline",
                CloseOnAuthenticationExpiration = true,
            };

            var provider = await binding.InvokeBuildAsync(attr, CreateBindingData());

            var info = Assert.IsType<SignalRConnectionInfo>(await provider.GetValueAsync());
            Assert.Equal(effectiveLifetimeSeconds, info.TokenLifetimeSeconds);
            Assert.Equal(TimeSpan.FromSeconds(requestedLifetimeSeconds), capturedOptions.Value.TokenLifetime);
            Assert.Equal(expected, capturedOptions.Value.AuthenticationExpiresOn);
            Assert.True(capturedOptions.Value.CloseOnAuthenticationExpiration);
        }

        [Fact]
        public async Task BuildAsync_RefreshEnabled_ReturnsTokenLifetimeWithoutIdTokenOrDeadline()
        {
            var (binding, capturedOptions) = CreateBinding(null, useValidator: false, refreshNegotiationResult: CreateNegotiationResult());
            var attribute = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                EnableAuthenticationRefresh = true,
            };

            var provider = await binding.InvokeBuildAsync(attribute, CreateBindingData());

            var info = Assert.IsType<SignalRConnectionInfo>(await provider.GetValueAsync());
            Assert.Equal(111, info.TokenLifetimeSeconds);
            Assert.Null(capturedOptions.Value.AuthenticationExpiresOn);
        }

        [Fact]
        public async Task BuildAsync_ConfigurerReturnsReplacement_PreservesLegacyNegotiationBehavior()
        {
            var originalExpiresOn = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds());
            var replacement = new SignalRConnectionDetail
            {
                UserId = "replacement-user",
                Claims = new List<Claim> { new Claim("replacement", "claim") },
            };
            var configurer = new Mock<ISignalRConnectionInfoConfigurer>();
            configurer.SetupGet(c => c.Configure).Returns((_, _, _) => replacement);
            var (binding, capturedOptions) = CreateBinding(configurer.Object);
            var attr = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                ConnectionStringSetting = ConnectionStringSetting,
                UserId = "original-user",
                IdToken = CreateDeadlineToken(originalExpiresOn, new Claim("name", "John Doe")),
                ClaimTypeList = new[] { "name" },
                AuthenticationExpiresOnClaimType = "deadline",
            };

            var provider = await binding.InvokeBuildAsync(attr, CreateBindingData());
            var value = await provider.GetValueAsync();

            var info = Assert.IsType<SignalRConnectionInfo>(value);
            Assert.Equal("access-token", info.AccessToken);
            Assert.Equal("original-user", capturedOptions.Value.UserId);
            Assert.Equal(originalExpiresOn, capturedOptions.Value.AuthenticationExpiresOn);
            var claim = Assert.Single(capturedOptions.Value.Claims);
            Assert.Equal("name", claim.Type);
            Assert.Equal("John Doe", claim.Value);
        }

        [Fact]
        public async Task BuildAsync_NoDeadlineAndConfigurerReturnsNull_RetainsUserClaims()
        {
            var configurer = new Mock<ISignalRConnectionInfoConfigurer>();
            configurer.SetupGet(c => c.Configure).Returns((_, _, _) => null);
            var (binding, capturedOptions) = CreateBinding(configurer.Object);
            var attr = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                ConnectionStringSetting = ConnectionStringSetting,
                UserId = "original-user",
                IdToken = IdToken,
                ClaimTypeList = new[] { "name" },
            };

            var provider = await binding.InvokeBuildAsync(attr, CreateBindingData());
            var value = await provider.GetValueAsync();

            Assert.IsType<SignalRConnectionInfo>(value);
            Assert.Equal("original-user", capturedOptions.Value.UserId);
            Assert.Null(capturedOptions.Value.AuthenticationExpiresOn);
            var claim = Assert.Single(capturedOptions.Value.Claims);
            Assert.Equal("name", claim.Type);
            Assert.Equal("John Doe", claim.Value);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task BuildAsync_ConfigurerFailure_PropagatesOriginalException(bool rejectsIdentity)
        {
            var failure = rejectsIdentity
                ? (Exception)new SecurityTokenValidationException("Missing user ID.")
                : new InvalidOperationException("Configuration error.");
            var configurer = new Mock<ISignalRConnectionInfoConfigurer>();
            configurer.SetupGet(c => c.Configure).Returns((_, _, _) => throw failure);
            var (binding, capturedOptions) = CreateBinding(configurer.Object);
            var attr = new SignalRConnectionInfoAttribute { HubName = HubName, ConnectionStringSetting = ConnectionStringSetting };

            Assert.Same(failure, await Record.ExceptionAsync(() => binding.InvokeBuildAsync(attr, CreateBindingData())));
            Assert.Null(capturedOptions.Value);
        }

        [Fact]
        public async Task BuildAsync_ClaimDeadline_CapsAtVerifiedTokenExpiration()
        {
            var (binding, options) = CreateBinding(null, useValidator: false);
            var expires = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();
            var attribute = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                IdToken = CreateDeadlineToken(
                    DateTimeOffset.FromUnixTimeSeconds(expires + 60),
                    DateTimeOffset.FromUnixTimeSeconds(expires)),
                AuthenticationExpiresOnClaimType = "deadline",
            };

            var provider = await binding.InvokeBuildAsync(attribute, CreateBindingData());

            Assert.IsType<SignalRConnectionInfo>(await provider.GetValueAsync());
            Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(expires), options.Value.AuthenticationExpiresOn);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("missing")]
        [InlineData("invalid")]
        public async Task BuildAsync_ClaimDeadline_ReturnsNullForInvalidIdTokenClaim(string failure)
        {
            var (binding, options) = CreateBinding(null, useValidator: false);
            var expires = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
            var attribute = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                IdToken = failure is null ? null : new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                    claims: failure == "missing"
                        ? new[] { new Claim("exp", expires) }
                        : new[] { new Claim("exp", expires), new Claim("deadline", "invalid") })),
                AuthenticationExpiresOnClaimType = "deadline",
            };

            var provider = await binding.InvokeBuildAsync(attribute, CreateBindingData());
            Assert.Null(await provider.GetValueAsync());
            Assert.Null(options.Value);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task BuildAsync_ClaimDeadline_ReturnsNullForExpiredClaimAfterValidation(bool expiredToken)
        {
            var (binding, options) = CreateBinding(null);
            var future = DateTimeOffset.UtcNow.AddHours(1);
            var past = DateTimeOffset.UtcNow.AddMinutes(-1);
            var attribute = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                IdToken = CreateDeadlineToken(expiredToken ? future : past, expiredToken ? past : future),
                AuthenticationExpiresOnClaimType = "deadline",
            };

            var provider = await binding.InvokeBuildAsync(attribute, CreateBindingData());

            Assert.Null(await provider.GetValueAsync());
            Assert.Null(options.Value);
        }

        [Fact]
        public async Task BuildAsync_ClaimDeadline_ValidatesBearerBeforeResolvingMissingIdToken()
        {
            var validator = new Mock<ISecurityTokenValidator>(MockBehavior.Strict);
            validator.Setup(v => v.ValidateToken(It.IsAny<HttpRequest>())).Returns(SecurityTokenResult.Empty());
            var (binding, options) = CreateBinding(null, tokenValidator: validator.Object);
            var attribute = new SignalRConnectionInfoAttribute
            {
                HubName = HubName,
                AuthenticationExpiresOnClaimType = "exp",
            };

            var provider = await binding.InvokeBuildAsync(attribute, CreateBindingData());

            validator.Verify(v => v.ValidateToken(It.IsAny<HttpRequest>()), Times.Once);
            Assert.Null(await provider.GetValueAsync());
            Assert.Null(options.Value);
        }

        private static string CreateDeadlineToken(DateTimeOffset deadline, params Claim[] claims) =>
            CreateDeadlineToken(deadline, deadline.AddHours(1), claims);

        private static string CreateDeadlineToken(DateTimeOffset deadline, DateTimeOffset expiration, params Claim[] claims) =>
            new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                claims: new[] { new Claim("deadline", deadline.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)) }.Concat(claims),
                expires: expiration.UtcDateTime));

        private static NegotiationResult CreateNegotiationResult() =>
            (NegotiationResult)Activator.CreateInstance(
                typeof(NegotiationResult), BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null, args: new object[] { "https://example.test/client", "access-token", 111 }, culture: null);

        private static (TestableConnectionBinding Binding, StrongBox<NegotiationOptions> CapturedOptions) CreateBinding(
            ISignalRConnectionInfoConfigurer configurer,
            bool useValidator = true,
            NegotiationResult refreshNegotiationResult = null,
            ISecurityTokenValidator tokenValidator = null)
        {
            var capturedOptions = new StrongBox<NegotiationOptions>();
            var hubContext = new Mock<ServiceHubContext>(MockBehavior.Strict);
            if (refreshNegotiationResult is null)
            {
                hubContext
                    .Setup(c => c.NegotiateAsync(It.IsAny<NegotiationOptions>(), It.IsAny<CancellationToken>()))
                    .Callback<NegotiationOptions, CancellationToken>((options, _) => capturedOptions.Value = options)
                    .Returns(new ValueTask<NegotiationResponse>(new NegotiationResponse
                    {
                        Url = "https://example.test/client",
                        AccessToken = "access-token",
                    }));
            }
            else
            {
                hubContext
                    .Setup(c => c.NegotiateWithTokenLifetimeAsync(It.IsAny<NegotiationOptions>(), It.IsAny<CancellationToken>()))
                    .Callback<NegotiationOptions, CancellationToken>((options, _) => capturedOptions.Value = options)
                    .ReturnsAsync(refreshNegotiationResult);
            }
            StaticServiceHubContextStore.ServiceManagerStore = Mock.Of<IServiceManagerStore>(s =>
                s.GetOrAddByConnectionStringKey(It.IsAny<string>()).GetAsync(It.IsAny<string>())
                    == new ValueTask<IServiceHubContext>(hubContext.Object));
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string> { [ConnectionStringSetting] = ConnectionString })
                .Build();
            var parameter = typeof(ParameterHolder).GetMethod(nameof(ParameterHolder.Method)).GetParameters()[0];
            var context = new BindingProviderContext(parameter, new Dictionary<string, Type>(), CancellationToken.None);
            var validator = new Mock<ISecurityTokenValidator>();
            validator.Setup(v => v.ValidateToken(It.IsAny<HttpRequest>()))
                .Returns(SecurityTokenResult.Success(new ClaimsPrincipal(new ClaimsIdentity())));

            return (new TestableConnectionBinding(context, configuration, Mock.Of<INameResolver>(), useValidator ? tokenValidator ?? validator.Object : null, configurer), capturedOptions);
        }

        private static IReadOnlyDictionary<string, object> CreateBindingData() =>
            new Dictionary<string, object> { [HttpRequestName] = new DefaultHttpContext().Request };

        private sealed class StrongBox<T>
        {
            public T Value { get; set; }
        }

        private sealed class TestableConnectionBinding : SignalRConnectionInputBinding
        {
            public TestableConnectionBinding(
                BindingProviderContext context,
                IConfiguration configuration,
                INameResolver nameResolver,
                ISecurityTokenValidator securityTokenValidator,
                ISignalRConnectionInfoConfigurer signalRConnectionInfoConfigurer)
                : base(context, configuration, nameResolver, securityTokenValidator, signalRConnectionInfoConfigurer)
            {
            }

            public Task<IValueProvider> InvokeBuildAsync(SignalRConnectionInfoAttribute attr, IReadOnlyDictionary<string, object> bindingData) =>
                BuildAsync(attr, bindingData);
        }
    }
}