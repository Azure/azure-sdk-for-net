// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Core.Storage;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.AI.AgentServer.Core.Tests.Storage;

[TestFixture]
[NonParallelizable]
public class FoundryStateStoreTests
{
    private const string BaseUrl = "https://foundry.example.com/storage/";
    private const string DefaultName = "langGraphCheckpoints/thread-abc";
    private string? _previousHostingEnvironment;

    [SetUp]
    public void SetUp()
    {
        _previousHostingEnvironment = Environment.GetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT");
        Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", "test");
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", _previousHostingEnvironment);
    }

    [Test]
    public void PublicEtagSurfaceUsesAzureEtag()
    {
        Assert.Multiple(() =>
        {
            Assert.That(
                typeof(StateStoreItem).GetProperty(nameof(StateStoreItem.Etag))!.PropertyType,
                Is.EqualTo(typeof(ETag)));
            Assert.That(
                typeof(StateStoreItemRef).GetProperty(nameof(StateStoreItemRef.Etag))!.PropertyType,
                Is.EqualTo(typeof(ETag)));
            Assert.That(
                typeof(StateStoreItemKey).GetProperty(nameof(StateStoreItemKey.Etag))!.PropertyType,
                Is.EqualTo(typeof(ETag)));
            Assert.That(
                typeof(FoundryStoragePreconditionException)
                    .GetProperty(nameof(FoundryStoragePreconditionException.CurrentETag))!
                    .PropertyType,
                Is.EqualTo(typeof(ETag)));
            Assert.That(
                typeof(FoundryStateStore)
                    .GetMethod(
                        nameof(FoundryStateStore.DeleteItemAsync),
                        [typeof(string), typeof(ETag), typeof(CancellationToken)])!
                    .GetParameters()[1]
                    .ParameterType,
                Is.EqualTo(typeof(ETag)));
            Assert.That(
                typeof(FoundryStateStore)
                    .GetMethods()
                    .Where(method =>
                        method.Name is nameof(FoundryStateStore.SetItemAsync)
                            or nameof(FoundryStateStore.DeleteItemAsync))
                    .SelectMany(method => method.GetParameters())
                    .Where(parameter => parameter.Name == "ifMatch")
                    .Select(parameter => parameter.ParameterType),
                Is.All.EqualTo(typeof(ETag)));
            Assert.That(
                typeof(AzureAIAgentServerCoreStorageModelFactory)
                    .GetMethods()
                    .Where(method =>
                        method.Name is nameof(AzureAIAgentServerCoreStorageModelFactory.StateStoreItem)
                            or nameof(AzureAIAgentServerCoreStorageModelFactory.StateStoreItemRef)
                            or nameof(AzureAIAgentServerCoreStorageModelFactory.StateStoreItemKey))
                    .Select(method => method.GetParameters().Single(parameter => parameter.Name == "etag").ParameterType),
                Is.All.EqualTo(typeof(ETag)));
        });
    }

    private static string Enc(string value)
    {
        string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        return encoded.TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    private static FoundryStateStore MakeStore(
        MockTransport transport,
        string name = DefaultName,
        bool userIsolation = false,
        int itemTtlSeconds = 2592000,
        string? description = null,
        IReadOnlyDictionary<string, string>? tags = null,
        string? userId = null)
    {
        var options = new FoundryStorageClientOptions { Transport = transport };
        var endpoint = new FoundryStorageEndpoint(BaseUrl);
        return new FoundryStateStore(
            name, new MockCredential(), endpoint, userIsolation, itemTtlSeconds, description, tags, userId, options);
    }

    private static MockResponse Json(int status, string json, params (string Name, string Value)[] headers)
    {
        var response = new MockResponse(status);
        response.SetContent(json);
        foreach ((string name, string value) in headers)
        {
            response.AddHeader(name, value);
        }

        return response;
    }

    private static string BodyOf(MockRequest request)
    {
        using var stream = new MemoryStream();
        request.Content!.WriteTo(stream, CancellationToken.None);
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static JsonElement BodyJson(MockRequest request) => JsonDocument.Parse(BodyOf(request)).RootElement;

    private static string StoreBody(
        string name = "checkpoints",
        bool userIsolation = false,
        int itemTtlSeconds = 2592000,
        string? description = null,
        string tags = "{}",
        int createdAt = 1,
        int updatedAt = 1)
    {
        string desc = description is null ? "null" : $"\"{description}\"";
        return $$"""
            {"id":"ss_1","object":"state_store","name":"{{name}}","user_isolation":{{(userIsolation ? "true" : "false")}},"item_ttl_seconds":{{itemTtlSeconds}},"description":{{desc}},"tags":{{tags}},"created_at":{{createdAt}},"updated_at":{{updatedAt}}}
            """;
    }

    // -- get_or_create orchestration -----------------------------------------

    [Test]
    public async Task GetOrCreate_ReturnsExistingStore_WhenPresent()
    {
        var transport = new MockTransport(Json(200, StoreBody()));

        FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync(
            "checkpoints", new MockCredential(), new Uri("https://foundry.example.com/"), false, 2592000,
            null, null, null, "v1", new FoundryStorageClientOptions { Transport = transport }, CancellationToken.None);

        Assert.That(transport.Requests, Has.Count.EqualTo(1));
        Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Get));
        Assert.That(store.Name, Is.EqualTo("checkpoints"));
    }

    [Test]
    public async Task GetOrCreate_CreatesStore_WhenAbsent()
    {
        var transport = new MockTransport(
            Json(404, """{"error":{"message":"not found"}}"""),
            Json(201, StoreBody()));

        FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync(
            "checkpoints", new MockCredential(), new Uri("https://foundry.example.com/"), false, 2592000,
            null, null, null, "v1", new FoundryStorageClientOptions { Transport = transport }, CancellationToken.None);

        Assert.That(transport.Requests, Has.Count.EqualTo(2));
        Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Get));
        Assert.That(transport.Requests[1].Method, Is.EqualTo(RequestMethod.Post));
        Assert.That(transport.Requests[1].Uri.ToString(), Is.EqualTo($"{BaseUrl}state_stores?api-version=v1"));
        Assert.That(store.Name, Is.EqualTo("checkpoints"));
    }

    [Test]
    public async Task GetOrCreate_Refetches_WhenCreateRaces()
    {
        var transport = new MockTransport(
            Json(404, """{"error":{"message":"not found"}}"""),
            Json(409, """{"error":{"message":"duplicate store"}}"""),
            Json(200, StoreBody()));

        FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync(
            "checkpoints", new MockCredential(), new Uri("https://foundry.example.com/"), false, 2592000,
            null, null, null, "v1", new FoundryStorageClientOptions { Transport = transport }, CancellationToken.None);

        Assert.That(transport.Requests, Has.Count.EqualTo(3));
        Assert.That(store.Name, Is.EqualTo("checkpoints"));
    }

    [Test]
    public async Task GetOrCreate_ForwardsCreationOptions()
    {
        var transport = new MockTransport(
            Json(404, """{"error":{"message":"not found"}}"""),
            Json(201, StoreBody("checkpoints", true, 600, "checkpoint store", """{"team":"agents"}""")));

        await FoundryStateStore.GetOrCreateAsync(
            "checkpoints", new MockCredential(), new Uri("https://foundry.example.com/"), true, 600,
            "checkpoint store", new Dictionary<string, string> { ["team"] = "agents" }, null, "v1",
            new FoundryStorageClientOptions { Transport = transport }, CancellationToken.None);

        JsonElement body = BodyJson(transport.Requests[1]);
        Assert.That(body.GetProperty("name").GetString(), Is.EqualTo("checkpoints"));
        Assert.That(body.GetProperty("user_isolation").GetBoolean(), Is.True);
        Assert.That(body.GetProperty("item_ttl_seconds").GetInt32(), Is.EqualTo(600));
        Assert.That(body.GetProperty("description").GetString(), Is.EqualTo("checkpoint store"));
        Assert.That(body.GetProperty("tags").GetProperty("team").GetString(), Is.EqualTo("agents"));
    }

    // -- get / get_item ------------------------------------------------------

    [Test]
    public async Task Get_ReturnsStoreDescriptor()
    {
        var transport = new MockTransport(Json(200, StoreBody(DefaultName, updatedAt: 2)));
        FoundryStateStore store = MakeStore(transport, name: DefaultName);

        StateStore? result = await store.GetAsync();

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
        Assert.That(request.Uri.ToString(), Is.EqualTo($"{BaseUrl}state_stores/{Enc(DefaultName)}?api-version=v1"));
        Assert.That(request.Headers.TryGetValue("x-ms-user-id", out _), Is.False);
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Name, Is.EqualTo(DefaultName));
        Assert.That(result.Id, Is.EqualTo("ss_1"));
        Assert.That(result.Description, Is.Null);
    }

    [Test]
    public async Task Get_ReturnsNull_WhenStoreAbsent()
    {
        var transport = new MockTransport(Json(404, """{"error":{"message":"not found"}}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        Assert.That(await store.GetAsync(), Is.Null);
    }

    [Test]
    public async Task GetItem_ReturnsItemWithValueAndMetadata()
    {
        var transport = new MockTransport(Json(
            200,
            """{"id":"it_1","object":"state_store.item","key":"step/1","value":{"done":true},"tags":{"kind":"checkpoint"},"etag":"\"0x8DD\"","created_at":10,"updated_at":20}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints", userId: "user-42");

        StateStoreItem? result = await store.GetItemAsync("step/1");

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
        Assert.That(request.Headers.TryGetValue("x-ms-user-id", out string? uid), Is.True);
        Assert.That(uid, Is.EqualTo("user-42"));
        Assert.That(
            request.Uri.ToString(),
            Is.EqualTo($"{BaseUrl}state_stores/{Enc("checkpoints")}/items/{Enc("step/1")}?api-version=v1"));
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Key, Is.EqualTo("step/1"));
        Assert.That(result.Value["done"].ToString(), Is.EqualTo("true"));
        Assert.That(result.Tags["kind"], Is.EqualTo("checkpoint"));
    }

    [Test]
    public async Task GetItem_ReturnsNull_WhenItemAbsent()
    {
        var transport = new MockTransport(Json(404, """{"error":{"message":"not found"}}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        Assert.That(await store.GetItemAsync("missing"), Is.Null);
    }

    // -- update --------------------------------------------------------------

    [Test]
    public async Task Update_SendsOnlyPresentFields()
    {
        var transport = new MockTransport(Json(
            200, StoreBody("prefs", description: "updated", tags: """{"env":"prod"}""", updatedAt: 3)));
        FoundryStateStore store = MakeStore(transport, name: "prefs");

        StateStore result = await store.UpdateAsync(new StateStoreUpdateOptions
        {
            Description = "updated",
            Tags = new Dictionary<string, string> { ["env"] = "prod" },
        });

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Patch));
        Assert.That(request.Uri.ToString(), Is.EqualTo($"{BaseUrl}state_stores/{Enc("prefs")}?api-version=v1"));
        JsonElement body = BodyJson(request);
        Assert.That(body.GetProperty("description").GetString(), Is.EqualTo("updated"));
        Assert.That(body.GetProperty("tags").GetProperty("env").GetString(), Is.EqualTo("prod"));
        Assert.That(result.UpdatedAt, Is.EqualTo(3));
    }

    // -- delete / delete_item ------------------------------------------------

    [Test]
    public async Task Delete_DeletesStore()
    {
        var transport = new MockTransport(Json(
            200, """{"id":"ss_1","object":"state_store","name":"prefs","deleted":true}"""));
        FoundryStateStore store = MakeStore(transport, name: "prefs");

        DeletedStateStore result = await store.DeleteAsync();

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Delete));
        Assert.That(request.Uri.ToString(), Is.EqualTo($"{BaseUrl}state_stores/{Enc("prefs")}?api-version=v1"));
        Assert.That(request.Headers.TryGetValue("x-ms-user-id", out _), Is.False);
        Assert.That(result.Deleted, Is.True);
    }

    [Test]
    public async Task Delete_ReturnsNullId_WhenStoreAlreadyAbsent()
    {
        var transport = new MockTransport(Json(
            200, """{"object":"state_store","name":"prefs","deleted":true}"""));
        FoundryStateStore store = MakeStore(transport, name: "prefs");

        DeletedStateStore result = await store.DeleteAsync();

        Assert.That(result.Id, Is.Null);
        Assert.That(result.Deleted, Is.True);
    }

    [Test]
    public async Task DeleteItem_ReturnsMarkerAndSendsHeaders()
    {
        var transport = new MockTransport(Json(
            200, """{"id":"it_1","object":"state_store.item","key":"step/1","deleted":true}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints", userId: "user-42");

        DeletedStateStoreItem result = await store.DeleteItemAsync(
            "step/1",
            ifMatch: new ETag("\"0x8DD\""));

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Delete));
        Assert.That(request.Headers.TryGetValue("If-Match", out string? ifMatch), Is.True);
        Assert.That(ifMatch, Is.EqualTo("\"0x8DD\""));
        Assert.That(request.Headers.TryGetValue("x-ms-user-id", out string? uid), Is.True);
        Assert.That(uid, Is.EqualTo("user-42"));
        Assert.That(result.Deleted, Is.True);
    }

    [Test]
    public async Task DeleteItem_ReturnsNullId_WhenItemAlreadyAbsent()
    {
        var transport = new MockTransport(Json(
            200, """{"object":"state_store.item","key":"step/1","deleted":true}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        DeletedStateStoreItem result = await store.DeleteItemAsync("step/1");

        Assert.That(result.Id, Is.Null);
        Assert.That(result.Deleted, Is.True);
    }

    // -- create_item / set_item ----------------------------------------------

    [Test]
    public async Task CreateItem_PostsKeyValueAndTags()
    {
        var transport = new MockTransport(Json(
            201, """{"id":"it_1","object":"state_store.item","key":"step/1","etag":"\"0x8DC\"","created_at":10,"updated_at":10}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        StateStoreItemRef result = await store.CreateItemAsync(
            "step/1",
            new Dictionary<string, BinaryData> { ["done"] = BinaryData.FromObjectAsJson(false) },
            new Dictionary<string, string> { ["kind"] = "checkpoint" });

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Post));
        Assert.That(request.Uri.ToString(), Is.EqualTo($"{BaseUrl}state_stores/{Enc("checkpoints")}/items?api-version=v1"));
        Assert.That(request.Headers.TryGetValue("If-Match", out _), Is.False);
        JsonElement body = BodyJson(request);
        Assert.That(body.GetProperty("key").GetString(), Is.EqualTo("step/1"));
        Assert.That(body.GetProperty("value").GetProperty("done").GetBoolean(), Is.False);
        Assert.That(body.GetProperty("tags").GetProperty("kind").GetString(), Is.EqualTo("checkpoint"));
        Assert.That(result.Etag, Is.EqualTo(new ETag("\"0x8DC\"")));
    }

    [Test]
    public async Task SetItem_PutsValueAndIfMatchHeader()
    {
        var transport = new MockTransport(Json(
            200,
            """{"id":"it_1","object":"state_store.item","key":"step/1","etag":"\"0x8DD\"","created_at":10,"updated_at":20}""",
            ("ETag", "\"0x8DD\"")));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        StateStoreItemRef result = await store.SetItemAsync(
            "step/1",
            new Dictionary<string, BinaryData> { ["done"] = BinaryData.FromObjectAsJson(true) },
            new Dictionary<string, string> { ["kind"] = "checkpoint" },
            ifMatch: new ETag("\"0x8DC\""));

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Put));
        Assert.That(
            request.Uri.ToString(),
            Is.EqualTo($"{BaseUrl}state_stores/{Enc("checkpoints")}/items/{Enc("step/1")}?api-version=v1"));
        Assert.That(request.Headers.TryGetValue("If-Match", out string? ifMatch), Is.True);
        Assert.That(ifMatch, Is.EqualTo("\"0x8DC\""));
        JsonElement body = BodyJson(request);
        Assert.That(body.GetProperty("value").GetProperty("done").GetBoolean(), Is.True);
        Assert.That(body.GetProperty("tags").GetProperty("kind").GetString(), Is.EqualTo("checkpoint"));
        Assert.That(result.Etag, Is.EqualTo(new ETag("\"0x8DD\"")));
    }

    [Test]
    public void SetItem_PreconditionExceptionCarriesAzureEtag()
    {
        var transport = new MockTransport(Json(
            412,
            """{"error":{"code":"etag_mismatch","message":"changed"}}""",
            ("ETag", "\"0x8DE\"")));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        FoundryStoragePreconditionException exception =
            Assert.ThrowsAsync<FoundryStoragePreconditionException>(
                async () => await store.SetItemAsync(
                    "step/1",
                    new Dictionary<string, BinaryData>
                    {
                        ["done"] = BinaryData.FromObjectAsJson(true),
                    },
                    ifMatch: new ETag("\"0x8DD\"")))!;

        Assert.That(exception.CurrentETag, Is.EqualTo(new ETag("\"0x8DE\"")));
    }

    [Test]
    public async Task SetItem_RequireExists_UsesWildcardIfMatch()
    {
        var transport = new MockTransport(Json(
            200, """{"id":"it_1","object":"state_store.item","key":"step/1","etag":"\"0x8DD\"","created_at":10,"updated_at":20}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        await store.SetItemAsync(
            "step/1",
            new Dictionary<string, BinaryData> { ["done"] = BinaryData.FromObjectAsJson(true) },
            requireExists: true);

        Assert.That(transport.SingleRequest.Headers.TryGetValue("If-Match", out string? ifMatch), Is.True);
        Assert.That(ifMatch, Is.EqualTo("*"));
    }

    [Test]
    public void SetItem_IfMatchAndRequireExists_AreMutuallyExclusive()
    {
        FoundryStateStore store = MakeStore(new MockTransport(Json(200, "{}")), name: "checkpoints");

        Assert.That(
            async () => await store.SetItemAsync(
                "step/1",
                new Dictionary<string, BinaryData> { ["done"] = BinaryData.FromObjectAsJson(true) },
                ifMatch: new ETag("\"0x8DC\""),
                requireExists: true),
            Throws.InstanceOf<ArgumentException>());
    }

    // -- list_keys -----------------------------------------------------------

    [Test]
    public async Task ListKeys_UsesQueryParametersAndReturnsPage()
    {
        var transport = new MockTransport(Json(
            200,
            """{"object":"list","data":[{"id":"it_1","object":"state_store.item","key":"step/1","tags":{"kind":"checkpoint"},"etag":"\"0x8DD\"","created_at":10,"updated_at":20}],"first_id":"it_1","last_id":"it_1","has_more":false}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints", userId: "user-42");

        StateStoreItemKeyPage page = await store.ListKeysAsync(
            tags: new Dictionary<string, string> { ["kind"] = "checkpoint" },
            limit: 10,
            after: "it_0",
            order: ListRequestOrder.Ascending);

        MockRequest request = transport.SingleRequest;
        Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
        Assert.That(request.Headers.TryGetValue("x-ms-user-id", out string? uid), Is.True);
        Assert.That(uid, Is.EqualTo("user-42"));
        string url = request.Uri.ToString();
        Assert.That(url, Does.StartWith($"{BaseUrl}state_stores/{Enc("checkpoints")}/items:keys?api-version=v1"));
        Assert.That(url, Does.Contain("tags.kind=checkpoint"));
        Assert.That(url, Does.Contain("limit=10"));
        Assert.That(url, Does.Contain("after=it_0"));
        Assert.That(url, Does.Contain("order=asc"));
        Assert.That(page.Keys, Has.Count.EqualTo(1));
        Assert.That(page.Keys[0].Key, Is.EqualTo("step/1"));
        Assert.That(page.FirstId, Is.EqualTo("it_1"));
        Assert.That(page.LastId, Is.EqualTo("it_1"));
        Assert.That(page.HasMore, Is.False);
    }

    [Test]
    public async Task ListKeys_DefaultsToDescendingOrder()
    {
        var transport = new MockTransport(Json(200, """{"object":"list","data":[],"has_more":false}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        await store.ListKeysAsync();

        Assert.That(
            transport.SingleRequest.Uri.ToString(),
            Is.EqualTo($"{BaseUrl}state_stores/{Enc("checkpoints")}/items:keys?api-version=v1&order=desc"));
    }

    [Test]
    public async Task ListKeys_WithCallIdAndNullOrder_DefaultsToDescendingOrder()
    {
        var transport = new MockTransport(Json(200, """{"object":"list","data":[],"has_more":false}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        await store.ListKeysAsync(
            tags: null,
            limit: null,
            after: null,
            before: null,
            order: null,
            callId: "explicit-call");

        Assert.That(transport.SingleRequest.Uri.ToString(), Does.EndWith("&order=desc"));
    }

    [Test]
    public async Task ListKeys_ForwardsCustomOrderValue()
    {
        var transport = new MockTransport(Json(200, """{"object":"list","data":[],"has_more":false}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");

        await store.ListKeysAsync(order: new ListRequestOrder("updated_desc"));

        Assert.That(transport.SingleRequest.Uri.ToString(), Does.EndWith("&order=updated_desc"));
    }

    [Test]
    public async Task ListKeys_LocalFallbackRejectsUnsupportedOrder()
    {
        string? previousHostingEnvironment = Environment.GetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT");
        string? previousStateRoot = Environment.GetEnvironmentVariable("AGENTSERVER_STATE_ROOT");
        string stateRoot = Path.Combine(Path.GetTempPath(), $"agentserver-state-store-{Guid.NewGuid():N}");
        try
        {
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", null);
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", stateRoot);
            FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync("unsupported-order-test");

            Assert.That(
                async () => await store.ListKeysAsync(order: new ListRequestOrder("updated_desc")),
                Throws.InstanceOf<NotSupportedException>());
        }
        finally
        {
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", previousHostingEnvironment);
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", previousStateRoot);
            if (Directory.Exists(stateRoot))
            {
                Directory.Delete(stateRoot, recursive: true);
            }
        }
    }

    [Test]
    public void ListKeys_AfterAndBefore_AreMutuallyExclusive()
    {
        FoundryStateStore store = MakeStore(new MockTransport(Json(200, "{}")), name: "checkpoints");

        Assert.That(
            async () => await store.ListKeysAsync(after: "it_0", before: "it_9"),
            Throws.InstanceOf<ArgumentException>());
    }

    [Test]
    public void ListKeys_RejectsNullResponse()
    {
        FoundryStateStore store = MakeStore(new MockTransport(Json(200, "null")), name: "checkpoints");

        FoundryStorageApiException exception = Assert.ThrowsAsync<FoundryStorageApiException>(
            async () => await store.ListKeysAsync())!;

        Assert.That(exception.Status, Is.EqualTo(200));
        Assert.That(exception.Message, Does.Contain("empty or unparseable response body"));
    }

    [Test]
    public void Get_RejectsNullResponse()
    {
        FoundryStateStore store = MakeStore(new MockTransport(Json(200, "null")), name: "checkpoints");

        FoundryStorageApiException exception = Assert.ThrowsAsync<FoundryStorageApiException>(
            async () => await store.GetAsync())!;

        Assert.That(exception.Status, Is.EqualTo(200));
        Assert.That(exception.Message, Does.Contain("empty or unparseable response body"));
    }

    [Test]
    public void EmptyItemKey_IsRejected()
    {
        FoundryStateStore store = MakeStore(new MockTransport(Json(200, "{}")), name: "checkpoints");

        Assert.That(
            async () => await store.GetItemAsync(string.Empty),
            Throws.InstanceOf<ArgumentException>());
    }

    [Test]
    public async Task ItemOperation_ForwardsAmbientCallId()
    {
        var transport = new MockTransport(Json(404, """{"error":{"message":"not found"}}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");
        FoundryAgentRequestContext? previous = FoundryAgentRequestContext.Exchange(
            new FoundryAgentRequestContext { CallId = "ambient-call" });

        try
        {
            await store.GetItemAsync("missing");
        }
        finally
        {
            FoundryAgentRequestContext.Exchange(previous);
        }

        Assert.That(
            transport.SingleRequest.Headers.TryGetValue(PlatformHeaders.FoundryCallId, out string? callId),
            Is.True);
        Assert.That(callId, Is.EqualTo("ambient-call"));
    }

    [Test]
    public async Task ItemOperation_ExplicitCallIdOverridesAmbientContext()
    {
        var transport = new MockTransport(Json(404, """{"error":{"message":"not found"}}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");
        FoundryAgentRequestContext? previous = FoundryAgentRequestContext.Exchange(
            new FoundryAgentRequestContext { CallId = "ambient-call" });

        try
        {
            await store.GetItemAsync("missing", callId: "explicit-call");
        }
        finally
        {
            FoundryAgentRequestContext.Exchange(previous);
        }

        Assert.That(
            transport.SingleRequest.Headers.TryGetValue(PlatformHeaders.FoundryCallId, out string? callId),
            Is.True);
        Assert.That(callId, Is.EqualTo("explicit-call"));
    }

    [Test]
    public async Task AllItemOperations_ForwardExplicitCallId()
    {
        const string itemRef =
            """{"id":"it_1","object":"state_store.item","key":"step/1","etag":"\"0x8DC\"","created_at":10,"updated_at":10}""";
        var transport = new MockTransport(
            Json(201, itemRef),
            Json(200, itemRef),
            Json(200,
                """{"id":"it_1","object":"state_store.item","key":"step/1","value":{"done":true},"etag":"\"0x8DC\"","created_at":10,"updated_at":10}"""),
            Json(200, """{"id":"it_1","object":"state_store.item","key":"step/1","deleted":true}"""),
            Json(200, """{"object":"list","data":[],"has_more":false}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");
        var value = new Dictionary<string, BinaryData>
        {
            ["done"] = BinaryData.FromObjectAsJson(true),
        };

        await store.CreateItemAsync("step/1", value, tags: null, callId: "explicit-call");
        await store.SetItemAsync(
            "step/1",
            value,
            tags: null,
            ifMatch: default,
            requireExists: false,
            callId: "explicit-call");
        await store.GetItemAsync("step/1", callId: "explicit-call");
        await store.DeleteItemAsync("step/1", ifMatch: default, callId: "explicit-call");
        await store.ListKeysAsync(
            tags: null,
            limit: null,
            after: null,
            before: null,
            order: ListRequestOrder.Descending,
            callId: "explicit-call");

        Assert.That(transport.Requests, Has.Count.EqualTo(5));
        foreach (MockRequest request in transport.Requests)
        {
            Assert.That(
                request.Headers.TryGetValue(PlatformHeaders.FoundryCallId, out string? callId),
                Is.True);
            Assert.That(callId, Is.EqualTo("explicit-call"));
        }
    }

    [Test]
    public async Task ExistingNullArgumentCallsRemainUnambiguous()
    {
        const string itemRef =
            """{"id":"it_1","object":"state_store.item","key":"step/1","etag":"\"0x8DC\"","created_at":10,"updated_at":10}""";
        var transport = new MockTransport(
            Json(201, itemRef),
            Json(200, itemRef),
            Json(200, """{"object":"list","data":[],"has_more":false}"""));
        FoundryStateStore store = MakeStore(transport, name: "checkpoints");
        var value = new Dictionary<string, BinaryData>
        {
            ["done"] = BinaryData.FromObjectAsJson(true),
        };

        await store.CreateItemAsync("step/1", value, null);
        await store.SetItemAsync("step/1", value, null);
        await store.ListKeysAsync(null);

        Assert.That(transport.Requests, Has.Count.EqualTo(3));
    }

    [TestCase(0)]
    [TestCase(-2)]
    public void GetOrCreate_RejectsInvalidItemTtl(int itemTtlSeconds)
    {
        var transport = new MockTransport();

        Assert.That(
            async () => await FoundryStateStore.GetOrCreateAsync(
                "invalid-ttl",
                new MockCredential(),
                new Uri("https://foundry.example.com/"),
                false,
                itemTtlSeconds,
                null,
                null,
                null,
                "v1",
                new FoundryStorageClientOptions { Transport = transport },
                CancellationToken.None),
            Throws.InstanceOf<ArgumentOutOfRangeException>());
        Assert.That(transport.Requests, Is.Empty);
    }

    [Test]
    public void GetOrCreate_RejectsUserIsolationInLocalFallback()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", null);

        Assert.That(
            async () => await FoundryStateStore.GetOrCreateAsync(
                "local-isolated",
                userIsolation: true),
            Throws.InstanceOf<NotSupportedException>());
    }

    [Test]
    public async Task LocalFallback_PersistsAcrossClientInstances()
    {
        string stateRoot = Path.Combine(Path.GetTempPath(), "agentserver-state-" + Guid.NewGuid().ToString("N"));
        string? previousRoot = Environment.GetEnvironmentVariable("AGENTSERVER_STATE_ROOT");
        string? previousHosting = Environment.GetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT");

        try
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", stateRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", null);

            FoundryStateStore first = await FoundryStateStore.GetOrCreateAsync(
                "local-checkpoints",
                credential: null);
            await first.SetItemAsync(
                "step/1",
                new Dictionary<string, BinaryData> { ["done"] = BinaryData.FromObjectAsJson(true) },
                tags: new Dictionary<string, string> { ["kind"] = "checkpoint" },
                ifMatch: default,
                requireExists: false,
                callId: "local-call");

            FoundryStateStore second = await FoundryStateStore.GetOrCreateAsync(
                "local-checkpoints",
                credential: null);
            StateStoreItem? item = await second.GetItemAsync("step/1", callId: "local-call");
            StateStoreItemKeyPage page = await second.ListKeysAsync(
                tags: new Dictionary<string, string> { ["kind"] = "checkpoint" },
                limit: null,
                after: null,
                before: null,
                order: ListRequestOrder.Descending,
                callId: "local-call");

            Assert.That(item, Is.Not.Null);
            Assert.That(item!.Value["done"].ToObjectFromJson<bool>(), Is.True);
            Assert.That(page.Keys.Select(key => key.Key), Is.EqualTo(new[] { "step/1" }));
            Assert.That(
                Directory.GetFiles(Path.Combine(stateRoot, "state_stores"), "*.json"),
                Has.Length.EqualTo(1));
            await second.DeleteItemAsync("step/1", ifMatch: default, callId: "local-call");
        }
        finally
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", previousRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", previousHosting);
            if (Directory.Exists(stateRoot))
            {
                Directory.Delete(stateRoot, recursive: true);
            }
        }
    }

    [Test]
    public async Task LocalFallback_IgnoresExplicitEndpointAndCredential()
    {
        string stateRoot = Path.Combine(Path.GetTempPath(), "agentserver-state-" + Guid.NewGuid().ToString("N"));
        string? previousRoot = Environment.GetEnvironmentVariable("AGENTSERVER_STATE_ROOT");
        string? previousHosting = Environment.GetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT");

        try
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", stateRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", null);

            FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync(
                "local-explicit-endpoint",
                new MockCredential(),
                new Uri("https://foundry.example.com/"));
            await store.SetItemAsync(
                "state",
                new Dictionary<string, BinaryData> { ["value"] = BinaryData.FromObjectAsJson(1) });

            StateStoreItem? item = await store.GetItemAsync("state");
            Assert.That(item, Is.Not.Null);
            Assert.That(item!.Value["value"].ToObjectFromJson<int>(), Is.EqualTo(1));
        }
        finally
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", previousRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", previousHosting);
            if (Directory.Exists(stateRoot))
            {
                Directory.Delete(stateRoot, recursive: true);
            }
        }
    }

    [Test]
    public async Task LocalFallback_EnforcesConflictsAndEtags()
    {
        string stateRoot = Path.Combine(Path.GetTempPath(), "agentserver-state-" + Guid.NewGuid().ToString("N"));
        string? previousRoot = Environment.GetEnvironmentVariable("AGENTSERVER_STATE_ROOT");
        string? previousHosting = Environment.GetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT");

        try
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", stateRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", null);

            FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync("local-etags", credential: null);
            StateStoreItemRef created = await store.CreateItemAsync(
                "counter",
                new Dictionary<string, BinaryData> { ["value"] = BinaryData.FromObjectAsJson(1) });

            Assert.That(
                async () => await store.CreateItemAsync(
                    "counter",
                    new Dictionary<string, BinaryData> { ["value"] = BinaryData.FromObjectAsJson(2) }),
                Throws.InstanceOf<FoundryStorageConflictException>());
            Assert.That(
                async () => await store.SetItemAsync(
                    "counter",
                    new Dictionary<string, BinaryData> { ["value"] = BinaryData.FromObjectAsJson(2) },
                    ifMatch: new ETag("\"stale\"")),
                Throws.InstanceOf<FoundryStoragePreconditionException>());

            StateStoreItemRef updated = await store.SetItemAsync(
                "counter",
                new Dictionary<string, BinaryData> { ["value"] = BinaryData.FromObjectAsJson(2) },
                ifMatch: created.Etag);
            Assert.That(updated.Etag, Is.Not.EqualTo(created.Etag));
        }
        finally
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", previousRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", previousHosting);
            if (Directory.Exists(stateRoot))
            {
                Directory.Delete(stateRoot, recursive: true);
            }
        }
    }

    [Test]
    public async Task LocalFallback_PreservesOriginalStoreConfiguration()
    {
        string stateRoot = Path.Combine(Path.GetTempPath(), "agentserver-state-" + Guid.NewGuid().ToString("N"));
        string? previousRoot = Environment.GetEnvironmentVariable("AGENTSERVER_STATE_ROOT");
        string? previousHosting = Environment.GetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT");

        try
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", stateRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", null);

            await FoundryStateStore.GetOrCreateAsync(
                "local-config",
                itemTtlSeconds: -1,
                description: "original");
            FoundryStateStore reopened = await FoundryStateStore.GetOrCreateAsync(
                "local-config",
                itemTtlSeconds: 60,
                description: "replacement");

            await reopened.SetItemAsync(
                "state",
                new Dictionary<string, BinaryData> { ["value"] = BinaryData.FromObjectAsJson(1) });

            StateStore? info = await reopened.GetAsync();
            StateStoreItem? item = await reopened.GetItemAsync("state");
            Assert.That(info!.ItemTtlSeconds, Is.EqualTo(-1));
            Assert.That(info.Description, Is.EqualTo("original"));
            Assert.That(item, Is.Not.Null);
        }
        finally
        {
            Environment.SetEnvironmentVariable("AGENTSERVER_STATE_ROOT", previousRoot);
            Environment.SetEnvironmentVariable("FOUNDRY_HOSTING_ENVIRONMENT", previousHosting);
            if (Directory.Exists(stateRoot))
            {
                Directory.Delete(stateRoot, recursive: true);
            }
        }
    }
}
