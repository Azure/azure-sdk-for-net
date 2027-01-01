// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Azure.SignalR;
using Microsoft.Azure.SignalR.Management;
using Microsoft.Azure.SignalR.Tests.Common;
using Microsoft.Azure.WebJobs.Extensions.SignalRService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using Constants = Microsoft.Azure.WebJobs.Extensions.SignalRService.Constants;

namespace SignalRServiceExtension.Tests
{
    public class NegotiateContextAsyncConverterTest
    {
        private const string HubName = "hub1";
        private const int Count = 3;

        private static readonly IEnumerable<ServiceEndpoint> PrimaryEndpoints = FakeEndpointUtils.GetFakeConnectionString(Count).Zip(Enumerable.Range(0, Count), (ConnStr, Id) => (ConnStr, Id))
            .Select(pair => new ServiceEndpoint(pair.ConnStr, EndpointType.Primary, $"p{pair.Id}"));

        private static readonly IEnumerable<ServiceEndpoint> SecondaryEndpoints = FakeEndpointUtils.GetFakeConnectionString(Count).Zip(Enumerable.Range(0, Count), (ConnStr, Id) => (ConnStr, Id))
            .Select(pair => new ServiceEndpoint(pair.ConnStr, EndpointType.Secondary, $"s{pair.Id}"));

        private static readonly IEnumerable<ServiceEndpoint> Endpoints = PrimaryEndpoints.Concat(SecondaryEndpoints);

        [Fact]
        public async Task EndpointsEqualFact()
        {
            var configuration = CreateTestConfiguration();
            var serviceManagerStore = new ServiceManagerStore(configuration, NullLoggerFactory.Instance, SingletonAzureComponentFactory.Instance, Options.Create(new SignalROptions()));
            var converter = new NegotiationContextAsyncConverter(serviceManagerStore);
            var attribute = new SignalRNegotiationAttribute { HubName = HubName };

            var endpointList = (await converter.ConvertAsync(attribute, default)).Endpoints.Select(e => e.Name);
            foreach (var expectedEndpoint in Endpoints)
            {
                Assert.Contains(expectedEndpoint.Name, endpointList);
            }
        }

        private static IConfiguration CreateTestConfiguration()
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
            configuration[Constants.ServiceTransportTypeName] = ServiceTransportType.Persistent.ToString();
            foreach (var e in Endpoints)
            {
                AddEndpointsToConfiguration(configuration, e);
            }

            return configuration;
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ConvertAsync_RefreshEnabled_ForwardsOptionsToEachEndpoint(bool configureDeadline)
        {
            var result = (NegotiationResult)Activator.CreateInstance(typeof(NegotiationResult),
                BindingFlags.Instance | BindingFlags.NonPublic, binder: null,
                args: new object[] { "https://example.test/client", "access-token", 111 }, culture: null);
            var endpoints = PrimaryEndpoints.Take(2).ToArray();
            var hub = new Mock<ServiceHubContext>(MockBehavior.Strict);
            hub.Setup(c => c.GetServiceEndpoints()).Returns(endpoints);
            var subHub = new Mock<ServiceHubContext>(MockBehavior.Strict);
            hub.Setup(c => c.WithEndpoints(It.IsAny<IEnumerable<ServiceEndpoint>>())).Returns(subHub.Object);
            var expiresOn = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds());
            subHub.Setup(c => c.NegotiateWithTokenLifetimeAsync(It.Is<NegotiationOptions>(options =>
                options.TokenLifetime == TimeSpan.FromSeconds(300) &&
                options.AuthenticationExpiresOn == (configureDeadline ? expiresOn : (DateTimeOffset?)null) &&
                options.CloseOnAuthenticationExpiration), It.IsAny<CancellationToken>())).ReturnsAsync(result);
            var store = Mock.Of<IServiceManagerStore>(s =>
                s.GetOrAddByConnectionStringKey(It.IsAny<string>()).GetAsync(HubName) == new ValueTask<IServiceHubContext>(hub.Object));
            var converter = new NegotiationContextAsyncConverter(store);

            var context = await converter.ConvertAsync(new SignalRNegotiationAttribute
            {
                HubName = HubName,
                EnableAuthenticationRefresh = true,
                TokenLifetimeSeconds = 300,
                IdToken = configureDeadline ? new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                    claims: new[] { new Claim("deadline", expiresOn.ToUnixTimeSeconds().ToString()) },
                    expires: expiresOn.AddHours(1).UtcDateTime)) : null,
                AuthenticationExpiresOnClaimType = configureDeadline ? "deadline" : null,
                CloseOnAuthenticationExpiration = true,
            }, CancellationToken.None);

            Assert.Equal(2, context.Endpoints.Count());
            Assert.All(context.Endpoints, endpoint => Assert.Equal(111, endpoint.ConnectionInfo.TokenLifetimeSeconds));
            subHub.Verify(c => c.NegotiateWithTokenLifetimeAsync(It.IsAny<NegotiationOptions>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        [Theory]
        [InlineData("missing-token")]
        [InlineData("malformed-token")]
        [InlineData("missing-claim")]
        [InlineData("expired-token")]
        [InlineData("expired-claim")]
        public async Task ConvertAsync_InvalidAuthenticationDeadline_ReturnsNullWithoutResolvingEndpoints(string failure)
        {
            var now = DateTimeOffset.UtcNow;
            var expiresOn = failure == "expired-token" ? now.AddMinutes(-1) : now.AddHours(1);
            var deadline = failure == "expired-claim" ? now.AddMinutes(-1) : now.AddMinutes(30);
            var idToken = failure switch
            {
                "missing-token" => null,
                "malformed-token" => "not-a-jwt",
                _ => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                    claims: failure == "missing-claim" ? null : new[] { new Claim("deadline", deadline.ToUnixTimeSeconds().ToString()) },
                    expires: expiresOn.UtcDateTime)),
            };
            var store = new Mock<IServiceManagerStore>(MockBehavior.Strict);
            var converter = new NegotiationContextAsyncConverter(store.Object);

            var context = await converter.ConvertAsync(new SignalRNegotiationAttribute
            {
                HubName = HubName,
                IdToken = idToken,
                AuthenticationExpiresOnClaimType = "deadline",
            }, CancellationToken.None);

            Assert.Null(context);
            store.VerifyNoOtherCalls();
        }

        private static void AddEndpointsToConfiguration(IConfiguration configuration, ServiceEndpoint endpoint)
        {
            configuration[$"{Constants.AzureSignalREndpoints}:{endpoint.Name}:{endpoint.EndpointType}"] = endpoint.ConnectionString;
        }
    }
}