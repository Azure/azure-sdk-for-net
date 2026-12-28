// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.CostManagement.PriceEstimation.Mocking;
using Azure.ResourceManager.CostManagement.PriceEstimation.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.CostManagement.PriceEstimation.Tests
{
    public class PriceEstimationOperationsTests : ClientTestBase
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string PollingUri = "https://management.azure.com/subscriptions/" + SubscriptionId +
            "/providers/Microsoft.CostManagement/estimatePricesOperationResults/operation-1?api-version=2026-10-01-preview";
        private const string ResultJson = """
            {
              "currency": "USD",
              "pricingAsOf": "2026-10-01T00:00:00Z",
              "coverage": "SubmittedPricingInputs",
              "results": [{
                "inputIndex": 0,
                "configuration": {
                  "resourceType": "Microsoft.Compute/virtualMachines",
                  "resourceApiVersion": "2024-07-01",
                  "defaultedFields": [],
                  "assumedUsageFields": [],
                  "appliedValues": [{"field": "/usage/enabled", "value": {"kind": "boolean", "value": false}}]
                },
                "monthly": {"status": "Partial", "knownAmount": 0},
                "upfront": {"status": "Unavailable"},
                "components": [],
                "issues": [],
                "assumptions": []
              }],
              "totals": {"monthly": {"status": "Partial", "knownAmount": 0}, "upfront": {"status": "Unavailable"}},
              "assumptions": []
            }
            """;

        public PriceEstimationOperationsTests(bool isAsync) : base(isAsync)
        {
        }

        [Test]
        public async Task EstimatePricesPreservesTypedInputsAndPollsToCompletion()
        {
            var transport = new MockTransport(
                PendingResponse(),
                PendingResponse(),
                new MockResponse(200).SetContent(ResultJson));
            var client = CreateClient(transport);
            var operation = await client.EstimatePricesAsync(WaitUntil.Started, CreateContent());
            Assert.That(operation.HasCompleted, Is.False);

            using var body = new MemoryStream();
            transport.Requests[0].Content.WriteTo(body, default);
            using var document = JsonDocument.Parse(body.ToArray());
            var resource = document.RootElement.GetProperty("resources")[0];
            Assert.That(resource.GetProperty("resourceType").GetString(), Is.EqualTo("Microsoft.Compute/virtualMachines"));
            Assert.That(resource.TryGetProperty("ResourceType", out _), Is.False);
            var members = resource.GetProperty("inputs")[1].GetProperty("value").GetProperty("members");
            Assert.That(members[0].GetProperty("value").GetProperty("kind").GetString(), Is.EqualTo("boolean"));
            Assert.That(members[0].GetProperty("value").GetProperty("value").GetBoolean(), Is.False);
            Assert.That(members[0].GetProperty("value").TryGetProperty("isTrue", out _), Is.False);
            Assert.That(members[1].GetProperty("value").GetProperty("value").GetDouble(), Is.Zero);
            Assert.That(members[2].GetProperty("value").GetProperty("value").GetString(), Is.EqualTo("PayAsYouGo"));
            Assert.That(members[3].GetProperty("value").GetProperty("items").GetArrayLength(), Is.Zero);
            Assert.That(members[4].GetProperty("value").GetProperty("members").GetArrayLength(), Is.Zero);
            var nestedValue = members[5].GetProperty("value").GetProperty("items")[0]
                .GetProperty("members")[0].GetProperty("value");
            Assert.That(nestedValue.GetProperty("value").GetBoolean(), Is.False);

            Assert.That((await operation.UpdateStatusAsync()).Status, Is.EqualTo(202));
            Assert.That(operation.HasCompleted, Is.False);
            Assert.That((await operation.UpdateStatusAsync()).Status, Is.EqualTo(200));
            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.HasValue, Is.True);
            Assert.That(operation.Value.PricingEffectiveOn, Is.EqualTo(new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(operation.Value.Coverage, Is.EqualTo("SubmittedPricingInputs"));
            Assert.That(operation.Value.Results[0].Configuration.ResourceType,
                Is.EqualTo(new ResourceType("microsoft.compute/VIRTUALMACHINES")));
            var appliedValue = operation.Value.Results[0].Configuration.AppliedValues[0].Value;
            Assert.That(appliedValue, Is.TypeOf<PriceEstimateBooleanValue>());
            Assert.That(((PriceEstimateBooleanValue)appliedValue).IsTrue, Is.False);
            Assert.That(operation.Value.Totals.Monthly.Status, Is.EqualTo(EstimateCostStatus.Partial));
            Assert.That(operation.Value.Totals.Monthly.Amount, Is.Null);
            Assert.That(operation.Value.Totals.Monthly.KnownAmount, Is.Zero);
            Assert.That(operation.Value.Totals.Upfront.Status, Is.EqualTo(EstimateCostStatus.Unavailable));
            Assert.That(operation.Value.Totals.Upfront.Amount, Is.Null);
            Assert.That(operation.Value.Totals.Upfront.KnownAmount, Is.Null);
            Assert.That(transport.Requests.Count, Is.EqualTo(3));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath,
                Is.EqualTo("/subscriptions/" + SubscriptionId + "/providers/Microsoft.CostManagement/estimatePrices"));
            for (int index = 1; index < transport.Requests.Count; index++)
            {
                Assert.That(transport.Requests[index].Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(transport.Requests[index].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUri));
            }
        }

        [Test]
        public async Task TerminalPollingErrorDoesNotReturnAnEstimate()
        {
            var transport = new MockTransport(
                PendingResponse(),
                new MockResponse(400).SetContent(
                    """{"error":{"code":"EstimateAmountOutOfRange","message":"The estimated amount exceeds the supported range."}}"""));
            var client = CreateClient(transport);
            var operation = await client.EstimatePricesAsync(WaitUntil.Started, CreateContent());
            var exception = Assert.ThrowsAsync<RequestFailedException>(
                async () => await operation.WaitForCompletionAsync());
            Assert.That(exception.Status, Is.EqualTo(400));
            Assert.That(exception.ErrorCode, Is.EqualTo("EstimateAmountOutOfRange"));
            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.HasValue, Is.False);
            Assert.That(transport.Requests.Count, Is.EqualTo(2));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUri));
        }

        [Test]
        public async Task EstimatePricesOperationCanBeRehydratedWithoutPostingAgain()
        {
            var startTransport = new MockTransport(PendingResponse());
            var startClient = CreateClient(startTransport);
            var originalOperation = await startClient.EstimatePricesAsync(WaitUntil.Started, CreateContent());
            var rehydrationToken = originalOperation.GetRehydrationToken();
            Assert.That(rehydrationToken.HasValue, Is.True);
            Assert.That(startTransport.Requests.Count, Is.EqualTo(1));
            Assert.That(startTransport.SingleRequest.Method, Is.EqualTo(RequestMethod.Post));

            var resumeTransport = new MockTransport(
                PendingResponse(),
                new MockResponse(200).SetContent(ResultJson));
            var resumeArmClient = CreateArmClient(resumeTransport);
            ArmOperation<PriceEstimateResult> rehydratedOperation = IsAsync
                ? await ArmOperation.RehydrateAsync<PriceEstimateResult>(resumeArmClient, rehydrationToken.Value)
                : ArmOperation.Rehydrate<PriceEstimateResult>(resumeArmClient, rehydrationToken.Value);

            Assert.That(rehydratedOperation.HasCompleted, Is.False);
            if (IsAsync)
            {
                await rehydratedOperation.WaitForCompletionAsync();
            }
            else
            {
                rehydratedOperation.WaitForCompletion();
            }

            Assert.That(rehydratedOperation.HasCompleted, Is.True);
            Assert.That(rehydratedOperation.HasValue, Is.True);
            Assert.That(rehydratedOperation.Value.Currency, Is.EqualTo("USD"));
            Assert.That(rehydratedOperation.Value.PricingEffectiveOn, Is.EqualTo(new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(resumeTransport.Requests.Count, Is.EqualTo(2));
            for (int index = 0; index < resumeTransport.Requests.Count; index++)
            {
                Assert.That(resumeTransport.Requests[index].Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(resumeTransport.Requests[index].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUri));
            }
        }

        private static ArmClient CreateArmClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private MockableCostManagementPriceEstimationSubscriptionResource CreateClient(MockTransport transport)
        {
            var armClient = CreateArmClient(transport);
            return InstrumentClient(new MockableCostManagementPriceEstimationSubscriptionResource(
                armClient, new ResourceIdentifier("/subscriptions/" + SubscriptionId)));
        }

        private static MockResponse PendingResponse() =>
            new MockResponse(202).AddHeader("Location", PollingUri).AddHeader("Retry-After", "0");

        private static PriceEstimateContent CreateContent()
        {
            var usage = new PriceEstimateObjectValue(new[]
            {
                new PriceEstimateNamedValue("enabled", new PriceEstimateBooleanValue(false)),
                new PriceEstimateNamedValue("hours", new PriceEstimateNumberValue(0)),
                new PriceEstimateNamedValue("purchaseOption", new PriceEstimateStringValue("PayAsYouGo")),
                new PriceEstimateNamedValue("emptyArray", new PriceEstimateArrayValue(Array.Empty<PriceEstimateValue>())),
                new PriceEstimateNamedValue("emptyObject", new PriceEstimateObjectValue(Array.Empty<PriceEstimateNamedValue>())),
                new PriceEstimateNamedValue("nested", new PriceEstimateArrayValue(new PriceEstimateValue[]
                {
                    new PriceEstimateObjectValue(new[]
                    {
                        new PriceEstimateNamedValue("enabled", new PriceEstimateBooleanValue(false))
                    })
                }))
            });
            return new PriceEstimateContent(new[]
            {
                new PriceEstimateResourceInput(new ResourceType("Microsoft.Compute/virtualMachines"), "2024-07-01", new[]
                {
                    new PriceEstimateNamedValue("resource", new PriceEstimateObjectValue(Array.Empty<PriceEstimateNamedValue>())),
                    new PriceEstimateNamedValue("usage", usage)
                })
            });
        }
    }
}
