// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Quota.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Quota.Tests.Tests
{
    public class QuotaTransferTests
    {
        private const string SubscriptionId = "11111111-1111-1111-1111-111111111111";
        private const string DestinationSubscriptionId = "22222222-2222-2222-2222-222222222222";
        private const string TransferId = "33333333-3333-3333-3333-333333333333";
        private const string Scope = "/subscriptions/" + SubscriptionId + "/providers/Microsoft.Compute/locations/eastus";
        private const string DonorId = Scope + "/providers/Microsoft.Quota/quotaTransfers/donor-name";
        private const string IncomingId = Scope + "/providers/Microsoft.Quota/incomingQuotaTransfers/" + TransferId;
        private const string ApiVersion = "2026-12-01-preview";
        private const string SourceETag = "\"source-version\"";
        private const string Endpoint = "https://management.azure.com";
        private const string PollPath = "/subscriptions/" + SubscriptionId + "/providers/Microsoft.Quota/operations/transfer";

        [TestCase(false)]
        [TestCase(true)]
        public async Task CreateAndCancelDonorTransfer(bool async)
        {
            var transport = new MockTransport(
                JsonResponse(201, DonorJson("Pending", "Accepted"))
                    .AddHeader("Azure-AsyncOperation", Endpoint + PollPath)
                    .AddHeader("Retry-After", "0"),
                JsonResponse(200, "{\"status\":\"Succeeded\"}"),
                JsonResponse(200, DonorJson("Pending")),
                JsonResponse(200, DonorJson("Cancelled")));
            ArmClient client = CreateClient(transport);
            var data = new QuotaTransferData
            {
                Properties = new QuotaTransferProperties("Move cores", DestinationSubscriptionId, "cores", 10)
                {
                    Comment = "Capacity rebalance",
                    IsAutoApproveEnabled = false
                }
            };
            QuotaTransferCollection collection = client.GetQuotaTransfers(new ResourceIdentifier(Scope));

            ArmOperation<QuotaTransferResource> operation = async
                ? await collection.CreateOrUpdateAsync(WaitUntil.Started, "donor-name", data)
                : collection.CreateOrUpdate(WaitUntil.Started, "donor-name", data);
            Assert.That(operation.HasCompleted, Is.False);
            if (async)
                await operation.WaitForCompletionAsync();
            else
                operation.WaitForCompletion();

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Id.ToString(), Is.EqualTo(DonorId));
            Assert.That(operation.Value.Data.Properties.TransferId, Is.EqualTo(Guid.Parse(TransferId)));
            Assert.That(operation.Value.Data.Properties.TransferStatus, Is.EqualTo(QuotaTransferStatus.Pending));
            Assert.That(operation.Value.Data.Properties.ProvisioningState, Is.EqualTo(QuotaTransferProvisioningState.Succeeded));
            AssertRequest(transport.Requests[0], RequestMethod.Put, DonorId);
            using (var stream = new MemoryStream())
            {
                transport.Requests[0].Content.WriteTo(stream, default);
                using JsonDocument body = JsonDocument.Parse(stream.ToArray());
                JsonElement properties = body.RootElement.GetProperty("properties");
                Assert.That(properties.GetProperty("amount").GetInt64(), Is.EqualTo(10));
                Assert.That(properties.GetProperty("destinationSubscriptionId").GetString(), Is.EqualTo(DestinationSubscriptionId));
                Assert.That(properties.GetProperty("comment").GetString(), Is.EqualTo("Capacity rebalance"));
                Assert.That(properties.GetProperty("autoApprove").GetBoolean(), Is.False);
            }
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo(PollPath));
            AssertRequest(transport.Requests[2], RequestMethod.Get, DonorId);

            var content = new QuotaTransferCancelContent { Reason = "No longer needed" };
            Response<QuotaTransferResource> cancelled = async
                ? await operation.Value.CancelAsync(content)
                : operation.Value.Cancel(content);
            Assert.That(cancelled.Value.Data.Properties.TransferStatus, Is.EqualTo(QuotaTransferStatus.Canceled));
            AssertRequest(transport.Requests[3], RequestMethod.Post, DonorId + "/cancel");
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ApproveIncomingTransfer(bool async)
        {
            var transport = new MockTransport(
                JsonResponse(200, IncomingJson("Pending")),
                JsonResponse(202, "{}")
                    .AddHeader("Azure-AsyncOperation", Endpoint + PollPath)
                    .AddHeader("Location", Endpoint + IncomingId + "?api-version=" + ApiVersion)
                    .AddHeader("Retry-After", "0"),
                JsonResponse(200, "{\"status\":\"Succeeded\"}"),
                JsonResponse(200, IncomingJson("Completed")));
            IncomingQuotaTransferResource resource = CreateClient(transport).GetIncomingQuotaTransferResource(new ResourceIdentifier(IncomingId));
            Response<IncomingQuotaTransferResource> fetched = async ? await resource.GetAsync() : resource.Get();
            IncomingQuotaTransferProperties properties = fetched.Value.Data.Properties;
            Assert.That(properties.TransferId, Is.EqualTo(Guid.Parse(TransferId)));
            Assert.That(properties.TransferResourceId, Is.EqualTo(new ResourceIdentifier(DonorId)));
            Assert.That(properties.SourceETag, Is.EqualTo(new ETag(SourceETag)));

            var content = new IncomingQuotaTransferApproveContent { Comment = "Approved capacity" };
            ArmOperation<IncomingQuotaTransferResource> operation = async
                ? await resource.ApproveAsync(WaitUntil.Started, properties.SourceETag.Value.ToString(), content)
                : resource.Approve(WaitUntil.Started, properties.SourceETag.Value.ToString(), content);
            if (async)
                await operation.WaitForCompletionAsync();
            else
                operation.WaitForCompletion();

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Id.ToString(), Is.EqualTo(IncomingId));
            Assert.That(operation.Value.Data.Properties.TransferStatus, Is.EqualTo(QuotaTransferStatus.Completed));
            AssertRequest(transport.Requests[0], RequestMethod.Get, IncomingId);
            AssertRequest(transport.Requests[1], RequestMethod.Post, IncomingId + "/approve");
            AssertHeader(transport.Requests[1], "If-Match", SourceETag);
            Assert.That(transport.Requests[2].Uri.ToUri().AbsolutePath, Is.EqualTo(PollPath));
            AssertRequest(transport.Requests[3], RequestMethod.Get, IncomingId);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task RejectIncomingTransfer(bool async)
        {
            var transport = new MockTransport(JsonResponse(200, IncomingJson("Rejected")));
            IncomingQuotaTransferResource resource = CreateClient(transport).GetIncomingQuotaTransferResource(new ResourceIdentifier(IncomingId));
            var content = new IncomingQuotaTransferRejectContent { Reason = "Not required" };
            Response<IncomingQuotaTransferResource> response = async
                ? await resource.RejectAsync(SourceETag, content)
                : resource.Reject(SourceETag, content);

            Assert.That(response.Value.Data.Properties.TransferStatus, Is.EqualTo(QuotaTransferStatus.Rejected));
            AssertRequest(transport.SingleRequest, RequestMethod.Post, IncomingId + "/reject");
            AssertHeader(transport.SingleRequest, "If-Match", SourceETag);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void StaleETagIsReported(bool async, bool approve)
        {
            var transport = new MockTransport(JsonResponse(412,
                "{\"error\":{\"code\":\"SourceResourceModified\",\"message\":\"The source ETag is stale.\"}}"));
            IncomingQuotaTransferResource resource = CreateClient(transport).GetIncomingQuotaTransferResource(new ResourceIdentifier(IncomingId));
            const string stale = "\"stale-version\"";
            RequestFailedException exception = async
                ? Assert.ThrowsAsync<RequestFailedException>(async () =>
                {
                    if (approve)
                        await resource.ApproveAsync(WaitUntil.Completed, stale);
                    else
                        await resource.RejectAsync(stale);
                })
                : Assert.Throws<RequestFailedException>(() =>
                {
                    if (approve)
                        resource.Approve(WaitUntil.Completed, stale);
                    else
                        resource.Reject(stale);
                });

            Assert.That(exception.Status, Is.EqualTo(412));
            Assert.That(exception.ErrorCode, Is.EqualTo("SourceResourceModified"));
            AssertRequest(transport.SingleRequest, RequestMethod.Post, IncomingId + (approve ? "/approve" : "/reject"));
            AssertHeader(transport.SingleRequest, "If-Match", "\"stale-version\"");
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task ListsFollowContinuationLinks(bool async, bool incoming)
        {
            string path = Scope + "/providers/Microsoft.Quota/" + (incoming ? "incomingQuotaTransfers" : "quotaTransfers");
            string nextLink = Endpoint + path + "?api-version=" + ApiVersion + "&$skiptoken=opaque%2Btoken";
            string item = incoming ? IncomingJson("Pending") : DonorJson("Pending");
            var transport = new MockTransport(
                JsonResponse(200, "{\"value\":[" + item + "],\"nextLink\":" + JsonSerializer.Serialize(nextLink) + "}"),
                JsonResponse(200, "{\"value\":[" + item + "]}"));
            ArmClient client = CreateClient(transport);
            var ids = new List<ResourceIdentifier>();
            if (incoming)
            {
                IncomingQuotaTransferCollection collection = client.GetIncomingQuotaTransfers(new ResourceIdentifier(Scope));
                if (async)
                {
                    await foreach (IncomingQuotaTransferResource value in collection.GetAllAsync())
                        ids.Add(value.Id);
                }
                else
                    ids.AddRange(collection.GetAll().Select(value => value.Id));
            }
            else
            {
                QuotaTransferCollection collection = client.GetQuotaTransfers(new ResourceIdentifier(Scope));
                if (async)
                {
                    await foreach (QuotaTransferResource value in collection.GetAllAsync())
                        ids.Add(value.Id);
                }
                else
                    ids.AddRange(collection.GetAll().Select(value => value.Id));
            }

            Assert.That(ids.Select(id => id.ToString()), Is.EqualTo(new[] { incoming ? IncomingId : DonorId, incoming ? IncomingId : DonorId }));
            AssertRequest(transport.Requests[0], RequestMethod.Get, path);
            Assert.That(transport.Requests[1].Uri.ToUri().AbsoluteUri, Is.EqualTo(nextLink));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TransferMetadataRoundTrips(bool hasTransferId)
        {
            Guid? transferId = hasTransferId ? Guid.Parse(TransferId) : null;
            QuotaTransferProperties donor = ArmQuotaModelFactory.QuotaTransferProperties(
                transferId: transferId,
                displayName: "Move cores",
                destinationSubscriptionId: DestinationSubscriptionId,
                resourceName: "cores",
                amount: 10);
            IncomingQuotaTransferProperties incoming = ArmQuotaModelFactory.IncomingQuotaTransferProperties(
                transferId: transferId,
                transferResourceId: new ResourceIdentifier(DonorId),
                sourceETag: new ETag(SourceETag));

            BinaryData donorJson = ModelReaderWriter.Write(donor);
            BinaryData incomingJson = ModelReaderWriter.Write(incoming);
            Assert.That(ModelReaderWriter.Read<QuotaTransferProperties>(donorJson).TransferId, Is.EqualTo(transferId));
            IncomingQuotaTransferProperties roundTrip = ModelReaderWriter.Read<IncomingQuotaTransferProperties>(incomingJson);
            Assert.That(roundTrip.TransferId, Is.EqualTo(transferId));
            Assert.That(roundTrip.TransferResourceId, Is.EqualTo(incoming.TransferResourceId));
            Assert.That(roundTrip.SourceETag, Is.EqualTo(incoming.SourceETag));
            using JsonDocument wire = JsonDocument.Parse(incomingJson.ToString());
            Assert.That(wire.RootElement.GetProperty("transferRef").GetString(), Is.EqualTo(DonorId));
            Assert.That(wire.RootElement.GetProperty("sourceEtag").GetString(), Is.EqualTo(SourceETag));
        }

        [Test]
        public void QuotaFactoriesPreserveGAOptionalAndPositionalArguments()
        {
            TimeSpan period = TimeSpan.FromHours(1);
            QuotaProperties quota = ArmQuotaModelFactory.QuotaProperties(null, "Count", null, "cores", period, true, null);
            Assert.That(quota.Unit, Is.EqualTo("Count"));
            Assert.That(quota.ResourceTypeName, Is.EqualTo("cores"));
            Assert.That(quota.QuotaPeriod, Is.EqualTo(period));
            Assert.That(ArmQuotaModelFactory.QuotaProperties().Comment, Is.Null);
            Assert.That(ArmQuotaModelFactory.QuotaProperties(null, "Bytes").Unit, Is.EqualTo("Bytes"));
            Assert.That(ArmQuotaModelFactory.QuotaProperties(unit: "Bytes").Unit, Is.EqualTo("Bytes"));
            Assert.That(ArmQuotaModelFactory.QuotaProperties(comment: "reason").Comment, Is.EqualTo("reason"));
            Func<QuotaLimitJsonObject, string, QuotaRequestResourceName, string, TimeSpan?, bool?, BinaryData, QuotaProperties> quotaFactory = ArmQuotaModelFactory.QuotaProperties;
            Assert.That(quotaFactory(null, "Count", null, "cores", period, true, null).QuotaPeriod, Is.EqualTo(period));

            Guid requestId = Guid.Parse(TransferId);
            QuotaSubRequestDetail request = ArmQuotaModelFactory.QuotaSubRequestDetail(null, "cores", "Count", QuotaRequestState.Succeeded, "done", requestId, null);
            Assert.That(request.ResourceTypeName, Is.EqualTo("cores"));
            Assert.That(request.Unit, Is.EqualTo("Count"));
            Assert.That(request.SubRequestId, Is.EqualTo(requestId));
            Assert.That(ArmQuotaModelFactory.QuotaSubRequestDetail().Comment, Is.Null);
            Assert.That(ArmQuotaModelFactory.QuotaSubRequestDetail(null, "cores").ResourceTypeName, Is.EqualTo("cores"));
            Assert.That(ArmQuotaModelFactory.QuotaSubRequestDetail(message: "ready").Message, Is.EqualTo("ready"));
            Assert.That(ArmQuotaModelFactory.QuotaSubRequestDetail(comment: "reason").Comment, Is.EqualTo("reason"));
            Func<QuotaRequestResourceName, string, string, QuotaRequestState?, string, Guid?, QuotaLimitJsonObject, QuotaSubRequestDetail> requestFactory = ArmQuotaModelFactory.QuotaSubRequestDetail;
            Assert.That(requestFactory(null, "cores", "Count", QuotaRequestState.Succeeded, "done", requestId, null).SubRequestId, Is.EqualTo(requestId));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void GroupQuotaFactoriesPreserveGAOptionalAndPositionalArguments(bool limitProperties)
        {
            GroupQuotaDetails positional = limitProperties
                ? ArmQuotaModelFactory.GroupQuotaLimitProperties("cores", 100, "request", "Count", "sku", "Localized", 40)
                : ArmQuotaModelFactory.GroupQuotaDetails("cores", 100, "request", "Count", "sku", "Localized", 40);
            Assert.That(positional.ResourceName, Is.EqualTo("cores"));
            Assert.That(positional.Unit, Is.EqualTo("Count"));
            Assert.That(positional.Value, Is.EqualTo("sku"));
            Assert.That(positional.LocalizedValue, Is.EqualTo("Localized"));
            Assert.That(positional.AvailableLimit, Is.EqualTo(40));

            GroupQuotaDetails named = limitProperties
                ? ArmQuotaModelFactory.GroupQuotaLimitProperties(localizedValue: "Display", availableLimit: 30)
                : ArmQuotaModelFactory.GroupQuotaDetails(localizedValue: "Display", availableLimit: 30);
            Assert.That(named.LocalizedValue, Is.EqualTo("Display"));
            Assert.That(named.AvailableLimit, Is.EqualTo(30));
        }

        [Test]
        public void RequestDetailsFactoryPreservesGAOptionalAndPositionalArguments()
        {
            DateTimeOffset submitted = DateTimeOffset.Parse("2026-12-01T00:00:00Z");
            QuotaSubRequestDetail request = ArmQuotaModelFactory.QuotaSubRequestDetail(message: "done");
            QuotaRequestDetailData positional = ArmQuotaModelFactory.QuotaRequestDetailData(
                null, "request", default, null, QuotaRequestState.Succeeded, "ready", null, submitted, new[] { request });
            Assert.That(positional.Name, Is.EqualTo("request"));
            Assert.That(positional.RequestSubmitOn, Is.EqualTo(submitted));
            Assert.That(positional.Value.Single(), Is.SameAs(request));
            Assert.That(ArmQuotaModelFactory.QuotaRequestDetailData(message: "ready").Message, Is.EqualTo("ready"));
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse JsonResponse(int status, string json) => new MockResponse(status).WithJson(json);

        private static void AssertRequest(MockRequest request, RequestMethod method, string path)
        {
            Assert.That(request.Method, Is.EqualTo(method));
            Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(path));
            Assert.That(request.Uri.ToUri().Query, Does.Contain("api-version=" + ApiVersion));
        }

        private static void AssertHeader(MockRequest request, string name, string expected)
        {
            Assert.That(request.Headers.TryGetValue(name, out string value), Is.True);
            Assert.That(value, Is.EqualTo(expected));
        }

        private static string DonorJson(string status, string provisioningState = "Succeeded") => JsonSerializer.Serialize(new
        {
            id = DonorId,
            name = "donor-name",
            type = "Microsoft.Quota/quotaTransfers",
            properties = new
            {
                provisioningState,
                transferStatus = status,
                transferId = TransferId,
                displayName = "Move cores",
                destinationSubscriptionId = DestinationSubscriptionId,
                resourceName = "cores",
                amount = 10
            }
        });

        private static string IncomingJson(string status) => JsonSerializer.Serialize(new
        {
            id = IncomingId,
            name = TransferId,
            type = "Microsoft.Quota/incomingQuotaTransfers",
            properties = new
            {
                provisioningState = "Succeeded",
                transferStatus = status,
                transferId = TransferId,
                transferRef = DonorId,
                sourceEtag = SourceETag
            }
        });
    }
}
