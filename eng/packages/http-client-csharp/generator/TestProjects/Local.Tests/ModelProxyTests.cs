// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Buffers;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using BasicTypeSpec;
using NUnit.Framework;

#pragma warning disable SCME0007 // Model proxies are evaluation-only.

namespace TestProjects.Local.Tests
{
    // Mirrors the unbranded generator's ModelProxyTests for Azure clients, whose client options are Azure.Core's ClientOptions.
    public class ModelProxyTests
    {
        [Test]
        public void NestedModelReadsUseRegisteredProxy()
        {
            var proxy = new ThingProxy();
            var options = CreateOptions(proxy);

            var page = ReadPage("""{"items":[{"name":"first"},{"name":"second"}]}""", options);
            var roundTrip = ModelReaderWriter.Read<RoundTripModel>(
                BinaryData.FromString("""{"requiredModel":{"name":"nested"}}"""), options, BasicTypeSpecContext.Default);

            Assert.AreEqual(new[] { "proxy:first", "proxy:second" }, page.Items.Select(item => item.Name));
            Assert.AreEqual("proxy:nested", roundTrip?.RequiredModel.Name);
            Assert.AreEqual(3, proxy.ReadCount);
        }

        // A proxy that implements only the JSON members reads and writes nested models through the generated serialization:
        // its BinaryData read defaults to the JSON reader.
        [Test]
        public void NestedModelsUseJsonOnlyProxy()
        {
            var proxy = new JsonOnlyThingProxy();
            var options = CreateOptions(proxy);

            var roundTrip = ModelReaderWriter.Read<RoundTripModel>(
                BinaryData.FromString("""{"requiredModel":{"name":"nested"}}"""), options, BasicTypeSpecContext.Default);
            var written = ModelReaderWriter.Write(new PageThingModel([CreateThing("item")]), options, BasicTypeSpecContext.Default);

            Assert.AreEqual("json:nested", roundTrip?.RequiredModel.Name);
            using var document = JsonDocument.Parse(written);
            Assert.AreEqual("item", document.RootElement.GetProperty("items")[0].GetProperty("json").GetString());
        }

        [Test]
        public void NestedModelWritesUseRegisteredProxy()
        {
            var proxy = new ThingProxy();
            var page = new PageThingModel([CreateThing("first"), CreateThing("second")]);

            var result = ModelReaderWriter.Write(page, CreateOptions(proxy), BasicTypeSpecContext.Default);

            using var document = JsonDocument.Parse(result);
            var items = document.RootElement.GetProperty("items").EnumerateArray().ToArray();
            Assert.AreEqual(new[] { "first", "second" }, items.Select(item => item.GetProperty("proxied").GetString()));
            Assert.AreEqual(2, proxy.WriteCount);
        }

        // RoundTripModel and ThingModel are dynamic models (they carry a JsonPatch), so these cover the dynamic model paths.
        [Test]
        public void NestedDynamicModelReadsUseRegisteredProxy()
        {
            var proxy = new ThingProxy();

            var model = ModelReaderWriter.Read<RoundTripModel>(
                BinaryData.FromString("""{"requiredString":"root","requiredModel":{"name":"single"}}"""),
                CreateOptions(proxy),
                BasicTypeSpecContext.Default);

            Assert.AreEqual("root", model?.RequiredString);
            Assert.AreEqual("proxy:single", model?.RequiredModel.Name);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        [Test]
        public void NestedDynamicModelWritesUseRegisteredProxy()
        {
            var proxy = new ThingProxy();

            var result = ModelReaderWriter.Write(CreateRoundTripModel(CreateThing("single")), CreateOptions(proxy), BasicTypeSpecContext.Default);

            using var document = JsonDocument.Parse(result);
            Assert.AreEqual("value", document.RootElement.GetProperty("requiredString").GetString());
            Assert.AreEqual("single", document.RootElement.GetProperty("requiredModel").GetProperty("proxied").GetString());
            Assert.AreEqual(1, proxy.WriteCount);
        }

        [Test]
        public void DecliningProxyFallsBackToModelSerialization()
        {
            var proxy = new ThingProxy(canHandle: false);
            var options = CreateOptions(proxy);

            var page = ReadPage("""{"items":[{"name":"first"}]}""", options);
            var result = ModelReaderWriter.Write(new PageThingModel([CreateThing("second")]), options, BasicTypeSpecContext.Default);

            Assert.AreEqual("first", page.Items.Single().Name);
            using var document = JsonDocument.Parse(result);
            var item = document.RootElement.GetProperty("items")[0];
            Assert.AreEqual("second", item.GetProperty("name").GetString());
            Assert.IsFalse(item.TryGetProperty("proxied", out _));
            Assert.AreEqual(0, proxy.ReadCount);
            Assert.AreEqual(0, proxy.WriteCount);
        }

        [Test]
        public void NestedXmlModelReadsUseRegisteredProxy()
        {
            var nestedProxy = new XmlNestedModelProxy();
            var itemProxy = new XmlItemProxy();
            var options = new ModelReaderWriterOptions("W");
            options.AddProxy(nestedProxy);
            options.AddProxy(itemProxy);

            var model = ModelReaderWriter.Read<XmlAdvancedModel>(
                BinaryData.FromString("""<XmlAdvancedModel><name>root</name><ItemCollection><Item itemId="1"><itemName>first</itemName><itemValue>1</itemValue></Item></ItemCollection><nestedModel nestedId="7"><value>nested</value></nestedModel></XmlAdvancedModel>"""),
                options,
                BasicTypeSpecContext.Default);

            Assert.AreEqual("proxy:nested", model?.NestedModel.Value);
            Assert.AreEqual(7, model?.NestedModel.NestedId);
            Assert.AreEqual("proxy:first", model?.Items.Single().ItemName);
            Assert.AreEqual(1, nestedProxy.ReadCount);
            Assert.AreEqual(1, itemProxy.ReadCount);
        }

        // Clients copy the proxies configured on their options into the options they use for every operation.
        [Test]
        public void ClientResponsesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(("""{"name":"hi"}""", "application/json"));

            var result = CreateClient(handler, proxy).SayHi("head", "query");

            Assert.AreEqual("proxy:hi", result.Value.Name);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        [Test]
        public void ClientRequestBodiesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(("""{"requiredModel":{"name":"response"}}""", "application/json"));

            var result = CreateClient(handler, proxy).HelloAgain("p2", "p1", CreateRoundTripModel(CreateThing("request")));

            using var request = JsonDocument.Parse(handler.RequestBodies.Single());
            Assert.AreEqual("request", request.RootElement.GetProperty("requiredModel").GetProperty("proxied").GetString());
            Assert.AreEqual("proxy:response", result.Value.RequiredModel.Name);
            Assert.AreEqual(1, proxy.WriteCount);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        [Test]
        public void ClientPagesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(
                ("""{"things":[{"name":"first"}],"next":"https://example.com/link?page=2"}""", "application/json"),
                ("""{"things":[{"name":"second"}]}""", "application/json"));

            var items = CreateClient(handler, proxy).GetWithNextLink().ToArray();

            Assert.AreEqual(new[] { "proxy:first", "proxy:second" }, items.Select(item => item.Name));
            Assert.AreEqual(2, handler.RequestBodies.Count);
        }

        // A proxy registered for a public page model also drives paging. The service here returns the next link under
        // another name and the proxy maps it, so reading the next link without the proxy would stop after the first page.
        [Test]
        public void PageModelProxyDrivesNextLink()
        {
            var proxy = new ThingPageProxy();
            var handler = new StubHandler(
                ("""{"things":[{"name":"first"}],"nextPage":"https://example.com/link/public?page=2"}""", "application/json"),
                ("""{"things":[{"name":"second"}]}""", "application/json"));

            var items = CreateClient(handler, proxy).GetWithPublicPageModel().ToArray();

            Assert.AreEqual(new[] { "first", "second" }, items.Select(item => item.Name));
            Assert.AreEqual(2, handler.RequestBodies.Count);
        }

        // Continuation token paging reads the token from each page with the client's options too.
        [Test]
        public void ClientContinuationTokenPagesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(
                ("""{"things":[{"name":"first"}],"nextToken":"next"}""", "application/json"),
                ("""{"things":[{"name":"second"}]}""", "application/json"));

            var items = CreateClient(handler, proxy).GetWithContinuationToken().ToArray();

            Assert.AreEqual(new[] { "proxy:first", "proxy:second" }, items.Select(item => item.Name));
            Assert.AreEqual(2, handler.RequestBodies.Count);
        }

        // Azure protocol pages return the items as BinaryData, written back with the proxy-free JSON options, so the pages
        // are read without the client's proxies and the items keep the service's payloads.
        [Test]
        public void ProtocolPagesKeepServiceItemPayloads()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(("""{"things":[{"name":"first","requiredUnion":"union","requiredBadDescription":"description","requiredNullableList":[1]}]}""", "application/json"));

            var items = CreateClient(handler, proxy).GetWithNextLink(new RequestContext()).ToArray();

            using var item = JsonDocument.Parse(items.Single());
            Assert.AreEqual("first", item.RootElement.GetProperty("name").GetString());
            Assert.AreEqual(0, proxy.ReadCount);
        }

        [Test]
        public void ClientRootRequestBodiesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(("""{"name":"response"}""", "application/json"));

            var result = CreateClient(handler, proxy).CreateLiteral(CreateThing("request"));

            using var request = JsonDocument.Parse(handler.RequestBodies.Single());
            Assert.AreEqual("request", request.RootElement.GetProperty("proxied").GetString());
            Assert.AreEqual("proxy:response", result.Value.Name);
            Assert.AreEqual(1, proxy.WriteCount);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        // Spread operations build the body model from the method's parameters, then write it with the client's options.
        [Test]
        public void ClientSpreadRequestBodiesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(("""{"name":"response"}""", "application/json"));

            CreateClient(handler, proxy).AnonymousBody("request", BinaryData.FromString("\"union\""), "description", [1]);

            using var request = JsonDocument.Parse(handler.RequestBodies.Single());
            Assert.AreEqual("request", request.RootElement.GetProperty("proxied").GetString());
            Assert.AreEqual(1, proxy.WriteCount);
        }

        // Operations whose response body is optional read it with the client's options when the service returns one.
        [Test]
        public void ClientOptionalResponsesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(("""{"name":"hi"}""", "application/json"));

            var result = CreateClient(handler, proxy).GetOptionalResponse();

            Assert.IsTrue(result.HasValue);
            Assert.AreEqual("proxy:hi", result.Value!.Name);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        [Test]
        public void ClientXmlResponsesUseClientOptionsProxiesForNestedModels()
        {
            var nestedProxy = new XmlNestedModelProxy();
            var itemProxy = new XmlItemProxy();
            var handler = new StubHandler(
                ("""<XmlAdvancedModel><name>root</name><ItemCollection><Item itemId="1"><itemName>first</itemName><itemValue>1</itemValue></Item></ItemCollection><nestedModel nestedId="7"><value>nested</value></nestedModel></XmlAdvancedModel>""", "application/xml"));

            var result = CreateClient(handler, options =>
            {
                options.AddProxy(nestedProxy);
                options.AddProxy(itemProxy);
            }).GetXmlAdvancedModel();

            Assert.AreEqual("proxy:nested", result.Value.NestedModel.Value);
            Assert.AreEqual("proxy:first", result.Value.Items.Single().ItemName);
            Assert.AreEqual(1, nestedProxy.ReadCount);
            Assert.AreEqual(1, itemProxy.ReadCount);
        }

        [Test]
        public void ClientXmlRequestBodiesUseClientOptionsProxiesForNestedModels()
        {
            var proxy = new XmlNestedModelProxy();
            var handler = new StubHandler(("""<XmlAdvancedModel><name>response</name></XmlAdvancedModel>""", "application/xml"));
            var body = CreateXmlAdvancedModel();

            CreateClient(handler, proxy).UpdateXmlAdvancedModel(body);

            var request = XElement.Parse(handler.RequestBodies.Single());
            Assert.AreEqual("proxied:nested", request.Element("nestedModel")?.Element("value")?.Value);
            Assert.AreEqual("7", request.Element("nestedModel")?.Attribute("nestedId")?.Value);
            Assert.AreEqual("proxied:another", request.Element(XName.Get("anotherModel", "http://www.contoso.com/anothermodel.dtd"))?.Element("value")?.Value);
            Assert.AreEqual(2, proxy.WriteCount);
        }

        // Clients whose options don't carry proxies send XML bodies exactly as shipped Azure libraries always have: through
        // XmlWriterContent, which writes a byte order mark and no XML declaration.
        [Test]
        public void XmlRequestBodiesWithoutProxiesKeepXmlWriterContentSerialization()
        {
            var body = CreateXmlAdvancedModel();
            var handler = new StubHandler(
                ("""<XmlAdvancedModel><name>response</name></XmlAdvancedModel>""", "application/xml"),
                ("""<Tree><species>tree</species><id>response</id><height>10</height><age>5</age></Tree>""", "application/xml"));
            var client = CreateClient(handler, _ => { });

            client.UpdateXmlAdvancedModel(body);
            client.GetPlantOperationsClient().UpdateTree(new Tree("request", 10, 5));

            RequestContent implicitContent = body;
            using var expected = new System.IO.MemoryStream();
            implicitContent.WriteTo(expected, default);
            CollectionAssert.AreEqual(expected.ToArray(), handler.RawRequestBodies[0]);
            Assert.AreEqual(
                "<Tree><species>tree</species><id>request</id><height>10</height><age>5</age></Tree>",
                ReadXmlWriterContent(handler.RawRequestBodies[1]));
        }

        // Clients without proxies write models nested in XML (wrapped, unwrapped, namespaced, and in lists and dictionaries)
        // exactly as shipped Azure libraries always have. The expected XML is what the generated code sent before model proxies.
        [Test]
        public void NestedXmlRequestBodiesWithoutProxiesKeepShippedSerialization()
        {
            var handler = new StubHandler(("""<XmlAdvancedModel><name>response</name></XmlAdvancedModel>""", "application/xml"));

            CreateClient(handler, _ => { }).UpdateXmlAdvancedModel(CreateNestedXmlAdvancedModel());

            Assert.AreEqual(NestedXmlAdvancedModelXml, ReadXmlWriterContent(handler.RawRequestBodies.Single()));
        }

        // Clients without proxies read models nested in XML (wrapped, unwrapped, namespaced, and in lists and dictionaries)
        // with the deserializers shipped Azure libraries have always used.
        [Test]
        public void NestedXmlResponsesWithoutProxiesKeepShippedDeserialization()
        {
            var handler = new StubHandler((NestedXmlAdvancedModelXml, "application/xml"));

            var model = CreateClient(handler, _ => { }).GetXmlAdvancedModel().Value;

            CollectionAssert.AreEqual(new[] { "id-unwrapped1/unwrapped1/1", "id-unwrapped2/unwrapped2/2" }, model.UnwrappedItems.Select(Describe));
            CollectionAssert.AreEqual(new[] { "id-wrapped/wrapped/3" }, model.Items.Select(Describe));
            Assert.AreEqual("7/nested", Describe(model.NestedModel));
            Assert.AreEqual("9/optionalNested", Describe(model.OptionalNestedModel));
            Assert.AreEqual("8/another", Describe(model.AnotherModel));
            CollectionAssert.AreEqual(new[] { "wrappedNamespaced" }, model.ModelsWithNamespaces.Select(m => m.Foo));
            CollectionAssert.AreEqual(new[] { "unwrappedNamespaced" }, model.UnwrappedModelsWithNamespaces.Select(m => m.Foo));
            CollectionAssert.AreEqual(new[] { "id-listOfList/listOfList/4" }, model.ListOfListFoo.Single().Select(Describe));
            Assert.AreEqual("id-dictionary/dictionary/5", Describe(model.DictionaryFoo["entry"]));
            Assert.AreEqual("id-dictionaryOfDictionary/dictionaryOfDictionary/6", Describe(model.DictionaryOfDictionaryFoo["outer"]["inner"]));
            CollectionAssert.AreEqual(new[] { "id-dictionaryList/dictionaryList/7" }, model.DictionaryListFoo["list"].Select(Describe));
            Assert.AreEqual("id-listOfDictionary/listOfDictionary/8", Describe(model.ListOfDictionaryFoo.Single()["entry"]));
        }

        // Clients whose options carry proxies write XML models through ModelReaderWriter so the proxies apply, then copy the
        // XML into the same XmlWriterContent, so XML bodies keep their framing.
        [Test]
        public void XmlRequestBodiesWithProxiesKeepXmlWriterContentFraming()
        {
            var proxy = new XmlAdvancedModelProxy();
            var handler = new StubHandler(("""<XmlAdvancedModel><name>response</name></XmlAdvancedModel>""", "application/xml"));

            CreateClient(handler, proxy).UpdateXmlAdvancedModel(CreateXmlAdvancedModel());

            Assert.AreEqual("<AdvancedXmlModel><name>proxied:root</name></AdvancedXmlModel>", ReadXmlWriterContent(handler.RawRequestBodies.Single()));
            Assert.AreEqual(1, proxy.WriteCount);
        }

        // Proxies registered for other types don't change the XML an Azure client sends.
        [Test]
        public void UnrelatedProxiesDoNotChangeXmlRequestBodies()
        {
            var body = CreateNestedXmlAdvancedModel();
            var withProxy = new StubHandler(("""<XmlAdvancedModel><name>response</name></XmlAdvancedModel>""", "application/xml"));
            var withoutProxy = new StubHandler(("""<XmlAdvancedModel><name>response</name></XmlAdvancedModel>""", "application/xml"));

            CreateClient(withProxy, new ThingProxy()).UpdateXmlAdvancedModel(body);
            CreateClient(withoutProxy, _ => { }).UpdateXmlAdvancedModel(body);

            Assert.AreEqual(ReadXmlWriterContent(withoutProxy.RawRequestBodies.Single()), ReadXmlWriterContent(withProxy.RawRequestBodies.Single()));
        }

        // A proxy can write a nested model as an empty element; copying it into the parent's XML must still complete.
        [Test]
        public void NestedXmlProxiesCanWriteEmptyElements()
        {
            var proxy = new EmptyXmlNestedModelProxy();
            var handler = new StubHandler(("""<XmlAdvancedModel><name>response</name></XmlAdvancedModel>""", "application/xml"));
            var client = CreateClient(handler, proxy);

            var update = Task.Run(() => client.UpdateXmlAdvancedModel(CreateXmlAdvancedModel()));

            Assert.IsTrue(update.Wait(TimeSpan.FromSeconds(10)), "Copying an empty nested element didn't complete.");
            var nested = XElement.Parse(handler.RequestBodies.Single()).Element("nestedModel");
            Assert.AreEqual("7", nested?.Attribute("nestedId")?.Value);
            Assert.IsTrue(nested?.IsEmpty);
        }

        // A model written with a name hint keeps its root element's prefix and namespace when the options carry proxies.
        [Test]
        public void XmlWritesWithNameHintKeepRootNamespace()
        {
            var clientOptions = new BasicTypeSpecClientOptions();
            clientOptions.AddProxy(new ThingProxy());
            var model = new XmlModelWithNamespace("value");

            var withoutProxies = WriteXmlWithNameHint(model, ModelSerializationExtensions.WireOptions);
            var withProxies = WriteXmlWithNameHint(model, clientOptions.ToWireOptions());

            Assert.AreEqual("""<ns1:XmlModelWithNamespace xmlns:ns1="http://www.example.com/namespace"><foo>value</foo></ns1:XmlModelWithNamespace>""", withoutProxies);
            Assert.AreEqual(withoutProxies, withProxies);
        }

        // Sub-clients receive the parent's options, so their JSON and XML reads and writes use the same proxies.
        [TestCase("application/json")]
        [TestCase("application/xml")]
        public void SubClientOperationsUseClientOptionsProxies(string contentType)
        {
            var proxy = new TreeProxy();
            var isXml = contentType == "application/xml";
            var response = isXml
                ? """<Tree><species>tree</species><id>response</id><height>10</height><age>5</age></Tree>"""
                : """{"species":"tree","id":"response","height":10,"age":5}""";
            var handler = new StubHandler((response, contentType));
            var plants = CreateClient(handler, proxy).GetPlantOperationsClient();

            var result = isXml ? plants.UpdateTree(new Tree("request", 10, 5)) : plants.UpdateTreeAsJson(new Tree("request", 10, 5));

            StringAssert.Contains("proxied:request", handler.RequestBodies.Single());
            Assert.AreEqual("proxy:response", result.Value.Id);
            Assert.AreEqual(isXml ? "X" : "J", proxy.LastWriteFormat);
            Assert.AreEqual(isXml ? "X" : "J", proxy.LastReadFormat);
            Assert.AreEqual(1, proxy.WriteCount);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        // Clients read and write models that also support JSON with the XML copy of their options when the payload is XML.
        // Proxies registered for other types don't change those operations: they match a client without proxies.
        [Test]
        public void UnrelatedProxiesDoNotChangeXmlOperations()
        {
            const string response = """<Tree><species>tree</species><id>response</id><height>10</height><age>5</age></Tree>""";
            var proxy = new ThingProxy();
            var withProxy = new StubHandler((response, "application/xml"));
            var withoutProxy = new StubHandler((response, "application/xml"));

            var proxied = CreateClient(withProxy, proxy).GetPlantOperationsClient().UpdateTree(new Tree("request", 10, 5));
            var plain = CreateClient(withoutProxy, _ => { }).GetPlantOperationsClient().UpdateTree(new Tree("request", 10, 5));

            Assert.AreEqual(withoutProxy.RequestBodies.Single(), withProxy.RequestBodies.Single());
            Assert.AreEqual("response", proxied.Value.Id);
            Assert.AreEqual(plain.Value.Id, proxied.Value.Id);
            Assert.AreEqual(0, proxy.ReadCount);
            Assert.AreEqual(0, proxy.WriteCount);
        }

        // Proxies see the "X" format for XML payloads, so a proxy that only supports JSON can decline them and the model's
        // own XML serialization is used.
        [Test]
        public void JsonOnlyProxyCanDeclineXmlOperations()
        {
            var handler = new StubHandler(
                ("""{"species":"tree","id":"json","height":10,"age":5}""", "application/json"),
                ("""<Tree><species>tree</species><id>xml</id><height>10</height><age>5</age></Tree>""", "application/xml"));
            var plants = CreateClient(handler, new JsonOnlyTreeProxy()).GetPlantOperationsClient();

            var json = plants.UpdateTreeAsJson(new Tree("json-request", 10, 5));
            var xml = plants.UpdateTree(new Tree("xml-request", 10, 5));

            StringAssert.Contains("json:json-request", handler.RequestBodies[0]);
            Assert.AreEqual("json:json", json.Value.Id);
            StringAssert.Contains("<id>xml-request</id>", handler.RequestBodies[1]);
            Assert.AreEqual("xml", xml.Value.Id);
        }

        // Each client creates one XML copy of its options and reuses it, so a proxy that reenters ModelReaderWriter with the
        // options it received is still stopped by System.ClientModel's reentry guard instead of recursing.
        [Test]
        public void ProxyReentryWithXmlOptionsIsDetected()
        {
            var handler = new StubHandler(("""<Tree><species>tree</species><id>response</id><height>10</height><age>5</age></Tree>""", "application/xml"));
            var plants = CreateClient(handler, new ReentrantTreeProxy()).GetPlantOperationsClient();

            var exception = Assert.Throws<InvalidOperationException>(() => plants.GetTree());
            StringAssert.Contains("reenter", exception?.Message);
        }

        // A proxy registered for a base type also reads and writes the types derived from it, whatever static type the
        // operation uses.
        [Test]
        public void BaseTypeProxyHandlesDerivedModels()
        {
            var proxy = new AnimalProxy();
            var handler = new StubHandler(
                ("""{"kind":"dog","name":"rex","trained":true,"breed":"lab"}""", "application/json"),
                ("""{"kind":"pet","name":"tom","trained":true}""", "application/json"));
            var client = CreateClient(handler, proxy);

            var dog = client.GetAnimalOperationsClient().UpdateDogAsAnimal(new Dog("rex", true, "lab"));
            var pet = client.GetPetOperationsClient().UpdatePetAsPet(new Pet("tom", true));

            Assert.AreEqual(new[] { "rex", "tom" }, handler.RequestBodies.Select(body => JsonDocument.Parse(body).RootElement.GetProperty("proxied").GetString()));
            Assert.IsInstanceOf<Dog>(dog.Value);
            Assert.AreEqual("proxy:rex", dog.Value.Name);
            Assert.AreEqual("proxy:tom", pet.Value.Name);
            Assert.AreEqual(2, proxy.WriteCount);
            Assert.AreEqual(2, proxy.ReadCount);
        }

        // A proxy for a base type can decline derived models through CanHandle; those keep their own serialization.
        [Test]
        public void BaseTypeProxyCanDeclineDerivedModels()
        {
            var proxy = new AnimalProxy(handlesDogs: false);
            var handler = new StubHandler(
                ("""{"kind":"dog","name":"rex","trained":true,"breed":"lab"}""", "application/json"),
                ("""{"kind":"pet","name":"tom","trained":true}""", "application/json"));
            var animals = CreateClient(handler, proxy).GetAnimalOperationsClient();

            var dog = animals.UpdateDogAsAnimal(new Dog("rex", true, "lab"));
            var pet = animals.UpdatePetAsAnimal(new Pet("tom", true));

            using var dogRequest = JsonDocument.Parse(handler.RequestBodies[0]);
            Assert.AreEqual("lab", dogRequest.RootElement.GetProperty("breed").GetString());
            Assert.AreEqual("rex", dog.Value.Name);
            using var petRequest = JsonDocument.Parse(handler.RequestBodies[1]);
            Assert.AreEqual("tom", petRequest.RootElement.GetProperty("proxied").GetString());
            Assert.AreEqual("proxy:tom", pet.Value.Name);
            Assert.AreEqual(1, proxy.WriteCount);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        // A proxy registered for a derived type doesn't handle its base types. Writes pick proxies by the model's runtime
        // type and reads by the requested type, so a dog sent as a pet is written by the dog proxy but read back as a pet.
        [Test]
        public void DerivedTypeProxyDoesNotHandleBaseModels()
        {
            var proxy = new DogProxy();
            var handler = new StubHandler(
                ("""{"kind":"pet","name":"tom","trained":true}""", "application/json"),
                ("""{"kind":"dog","name":"rex","trained":true,"breed":"lab"}""", "application/json"),
                ("""{"kind":"dog","name":"max","trained":true,"breed":"pug"}""", "application/json"));
            var client = CreateClient(handler, proxy);

            var pet = client.GetPetOperationsClient().UpdatePetAsPet(new Pet("tom", true));
            var dog = client.GetDogOperationsClient().UpdateDogAsDog(new Dog("rex", true, "lab"));
            var dogAsPet = client.GetPetOperationsClient().UpdateDogAsPet(new Dog("max", true, "pug"));

            using var petRequest = JsonDocument.Parse(handler.RequestBodies[0]);
            Assert.AreEqual("tom", petRequest.RootElement.GetProperty("name").GetString());
            Assert.AreEqual("tom", pet.Value.Name);
            using var dogRequest = JsonDocument.Parse(handler.RequestBodies[1]);
            Assert.AreEqual("rex", dogRequest.RootElement.GetProperty("proxied").GetString());
            Assert.AreEqual("proxy:rex", dog.Value.Name);
            using var dogAsPetRequest = JsonDocument.Parse(handler.RequestBodies[2]);
            Assert.AreEqual("max", dogAsPetRequest.RootElement.GetProperty("proxied").GetString());
            Assert.AreEqual("max", dogAsPet.Value.Name);
            Assert.AreEqual(2, proxy.WriteCount);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        // System.ClientModel doesn't expose whether options have proxies. Proxies can't be added to the shared options, so
        // nested reads with them keep the static deserializers; any other options may have proxies.
        [Test]
        public void ShouldReadThroughProxySkipsSharedOptionsAndUnbuildableModels()
        {
            Assert.IsFalse(ModelSerializationExtensions.WireOptions.ShouldReadThroughProxy<ThingModel>(BasicTypeSpecContext.Default));
            Assert.IsFalse(ModelReaderWriterOptions.Json.ShouldReadThroughProxy<ThingModel>(BasicTypeSpecContext.Default));
            Assert.IsFalse(ModelReaderWriterOptions.Xml.ShouldReadThroughProxy<ThingModel>(BasicTypeSpecContext.Default));

            var options = CreateOptions(new ThingProxy());

            Assert.IsTrue(options.ShouldReadThroughProxy<ThingModel>(BasicTypeSpecContext.Default));
            // Internal models are not registered in the generated context, so they keep the static deserializer.
            Assert.IsFalse(options.ShouldReadThroughProxy<PageThingModel>(BasicTypeSpecContext.Default));
        }

        // Clients create the XML copy of their options along with the wire options, so models that also support JSON keep
        // the client's proxies when they're read or written as XML.
        [Test]
        public void ToXmlOptionsReturnsXmlCopyOfClientOptions()
        {
            var proxy = new TreeProxy();
            var clientOptions = new BasicTypeSpecClientOptions();
            clientOptions.AddProxy(proxy);

            var options = clientOptions.ToWireOptions();
            var xmlOptions = options.ToXmlOptions();
            var tree = ModelReaderWriter.Read<Tree>(
                BinaryData.FromString("""<Tree><species>tree</species><id>response</id><height>10</height><age>5</age></Tree>"""),
                xmlOptions,
                BasicTypeSpecContext.Default);

            Assert.AreEqual("W", options.Format);
            Assert.AreEqual("X", xmlOptions.Format);
            Assert.AreSame(xmlOptions, options.ToXmlOptions());
            Assert.AreSame(xmlOptions, xmlOptions.ToXmlOptions());
            Assert.AreEqual("proxy:response", tree?.Id);
            Assert.AreEqual("X", proxy.LastReadFormat);
        }

        // Clients without proxies keep the shared options, whose XML counterpart is the shared XML options.
        [Test]
        public void ClientOptionsWithoutProxiesUseSharedOptions()
        {
            var options = new BasicTypeSpecClientOptions().ToWireOptions();

            Assert.AreSame(ModelSerializationExtensions.WireOptions, options);
            Assert.AreSame(ModelReaderWriterOptions.Xml, options.ToXmlOptions());
        }

        // Multipart bodies write their model parts with the client's options.
        [Test]
        public void ClientMultipartBodiesUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(HttpStatusCode.NoContent);
#pragma warning disable SCME0004 // Multipart file parts and content are evaluation-only.
            var cat = new Cat(
                "id",
                true,
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                new Dictionary<string, string>(),
                new Dictionary<string, ThingModel> { ["key"] = CreateThing("value") },
                [],
                [CreateThing("item")],
                [],
                BinaryData.FromString("image"),
                StringExtensibleEnum.One,
                StringFixedEnum.One,
                IntExtensibleEnum.One,
                IntFixedEnum.One);

            CreateClient(handler, proxy).UploadCat(cat);
#pragma warning restore SCME0004

            var body = handler.RequestBodies.Single();
            StringAssert.Contains("""{"proxied":"item"}""", body);
            StringAssert.Contains("""{"proxied":"value"}""", body);
            Assert.AreEqual(2, proxy.WriteCount);
        }

        // JSON Lines request bodies write each item with the client's options, so the client's proxies apply to every line.
        [Test]
        public async Task ClientJsonLinesRequestBodiesUseClientOptionsProxies()
        {
            var proxy = new StreamingItemProxy();
            var handler = new StubHandler(HttpStatusCode.NoContent);

            await CreateClient(handler, proxy).SendJsonLinesAsync(ToAsyncEnumerable(new StreamingItem("first"), new StreamingItem("second")));

            var proxied = handler.RequestBodies.Single().Split('\n').Select(line =>
            {
                using var document = JsonDocument.Parse(line);
                return document.RootElement.GetProperty("proxied").GetString();
            });
            Assert.AreEqual(new[] { "first", "second" }, proxied);
            Assert.AreEqual(2, proxy.WriteCount);
        }

        // Streamed JSON Lines responses read each item with the client's options.
        [Test]
        public async Task ClientJsonLinesResponsesUseClientOptionsProxies()
        {
            var proxy = new StreamingItemProxy();
            var handler = new StubHandler(("{\"message\":\"first\"}\n{\"message\":\"second\"}", "application/jsonl"));

            await using var result = await CreateClient(handler, proxy).ReceiveJsonLinesAsync();
            var messages = new List<string>();
            await foreach (var item in result)
            {
                messages.Add(item.Message);
            }

            Assert.AreEqual(new[] { "proxy:first", "proxy:second" }, messages);
            Assert.AreEqual(2, proxy.ReadCount);
        }

        // Server-sent event responses read each event's data with the client's options.
        [Test]
        public async Task ClientSseResponsesUseClientOptionsProxies()
        {
            var proxy = new StreamingItemProxy();
            var handler = new StubHandler((
                "event: item\ndata: {\"message\":\"first\"}\n\nevent: item\ndata: {\"message\":\"second\"}\n\ndata: [DONE]\n\n",
                "text/event-stream"));

            await using var result = await CreateClient(handler, proxy).ReceiveSseAsync();
            var messages = new List<string>();
            await foreach (var item in result)
            {
                messages.Add(item.Data.Message);
            }

            Assert.AreEqual(new[] { "proxy:first", "proxy:second" }, messages);
            Assert.AreEqual(2, proxy.ReadCount);
        }

        // Async operations and async paging read with the client's options too.
        [Test]
        public async Task ClientAsyncOperationsUseClientOptionsProxies()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(
                ("""{"name":"hi"}""", "application/json"),
                ("""{"things":[{"name":"first"}],"next":"https://example.com/link?page=2"}""", "application/json"),
                ("""{"things":[{"name":"second"}]}""", "application/json"));
            var client = CreateClient(handler, proxy);

            var result = await client.SayHiAsync("head", "query");
            var items = new List<ThingModel>();
            await foreach (var item in client.GetWithNextLinkAsync())
            {
                items.Add(item);
            }

            Assert.AreEqual("proxy:hi", result.Value.Name);
            Assert.AreEqual(new[] { "proxy:first", "proxy:second" }, items.Select(item => item.Name));
        }

        // Azure.Core's ClientOptions can't be frozen, so AddProxy still succeeds after a client is constructed. Clients take a
        // snapshot of the proxies when they're constructed, so proxies added afterward only apply to clients created later.
        [Test]
        public void ProxiesAddedAfterClientConstructionDoNotApply()
        {
            var proxy = new ThingProxy();
            var handler = new StubHandler(
                ("""{"name":"before"}""", "application/json"),
                ("""{"name":"after"}""", "application/json"));
            var options = CreateClientOptions(handler);
            var client = new BasicTypeSpecClient(new Uri("https://example.com"), new AzureKeyCredential("key"), options);

            options.AddProxy(proxy);
            var before = client.SayHi("head", "query");
            var after = new BasicTypeSpecClient(new Uri("https://example.com"), new AzureKeyCredential("key"), options).SayHi("head", "query");

            Assert.AreEqual("before", before.Value.Name);
            Assert.AreEqual("proxy:after", after.Value.Name);
            Assert.AreEqual(1, proxy.ReadCount);
        }

        private static ModelReaderWriterOptions CreateOptions<T>(PersistableModelProxy<T> proxy)
        {
            var options = new ModelReaderWriterOptions("W");
            options.AddProxy(proxy);
            return options;
        }

        private static BasicTypeSpecClient CreateClient<T>(StubHandler handler, PersistableModelProxy<T> proxy)
            => CreateClient(handler, options => options.AddProxy(proxy));

        private static BasicTypeSpecClient CreateClient(StubHandler handler, Action<BasicTypeSpecClientOptions> addProxies)
        {
            var options = CreateClientOptions(handler);
            addProxies(options);
            return new BasicTypeSpecClient(new Uri("https://example.com"), new AzureKeyCredential("key"), options);
        }

        private static BasicTypeSpecClientOptions CreateClientOptions(StubHandler handler)
        {
            var options = new BasicTypeSpecClientOptions
            {
                Transport = new HttpClientTransport(new HttpClient(handler))
            };
            options.Retry.MaxRetries = 0;
            return options;
        }

        // Returns the queued responses in order, or an empty response with the given status, and records each request body.
        private sealed class StubHandler : HttpMessageHandler
        {
            private readonly Queue<(string Content, string ContentType)> _responses;
            private readonly HttpStatusCode _statusCode = HttpStatusCode.OK;

            public StubHandler(params (string Content, string ContentType)[] responses)
            {
                _responses = new(responses);
            }

            public StubHandler(HttpStatusCode statusCode)
            {
                _responses = new();
                _statusCode = statusCode;
            }

            public List<string> RequestBodies { get; } = [];

            // The raw bytes of each request body, including any byte order mark, which RequestBodies drops.
            public List<byte[]> RawRequestBodies { get; } = [];

            protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var body = request.Content?.ReadAsByteArrayAsync(cancellationToken).GetAwaiter().GetResult() ?? [];
                RawRequestBodies.Add(body);
                RequestBodies.Add(request.Content?.ReadAsStringAsync(cancellationToken).GetAwaiter().GetResult() ?? string.Empty);
                if (_responses.Count == 0)
                {
                    return new HttpResponseMessage(_statusCode);
                }
                var (content, contentType) = _responses.Dequeue();
                return new HttpResponseMessage(_statusCode) { Content = new StringContent(content, Encoding.UTF8, contentType) };
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(Send(request, cancellationToken));
        }

        // PageThingModel is internal, so it is not buildable through the generated context; read it through its own interface.
        private static PageThingModel ReadPage(string json, ModelReaderWriterOptions options)
            => ((IPersistableModel<PageThingModel>)new PageThingModel([])).Create(BinaryData.FromString(json), options)
                ?? throw new InvalidOperationException("The payload doesn't contain a page.");

        // Reads the model a proxy transforms; the payloads in these tests always contain one.
        private static T ReadModel<T>(BinaryData data, ModelReaderWriterOptions options) where T : class
            => ModelReaderWriter.Read<T>(data, options, BasicTypeSpecContext.Default) ?? throw new InvalidOperationException($"The payload doesn't contain a {typeof(T).Name}.");

        // The model a proxy is writing; ProxiedModel is only null outside a proxy call.
        private static T GetProxiedModel<T>(ModelReaderWriterOptions options)
            => options.ProxiedModel is T model ? model : throw new InvalidOperationException($"The proxy isn't writing a {typeof(T).Name}.");

        private static ThingModel CreateThing(string name)
            => new(name, BinaryData.FromString("\"union\""), "description", [1]);

        private static RoundTripModel CreateRoundTripModel(ThingModel requiredModel)
            => new(
                "value",
                1,
                [],
                new Dictionary<string, StringExtensibleEnum>(),
                requiredModel,
                BinaryData.FromString("1"),
                new Dictionary<string, BinaryData>(),
                new ModelWithRequiredNullableProperties(null, null, null),
                BinaryData.FromBytes([1]));

        // XmlWriterContent writes a UTF-8 byte order mark and no XML declaration; returns the XML after the byte order mark.
        private static string ReadXmlWriterContent(byte[] body)
        {
            CollectionAssert.AreEqual(Encoding.UTF8.GetPreamble(), body.Take(3).ToArray(), "XML bodies start with a UTF-8 byte order mark.");
            var xml = Encoding.UTF8.GetString(body, 3, body.Length - 3);
            StringAssert.DoesNotStartWith("<?xml", xml);
            return xml;
        }

        private static string WriteXmlWithNameHint<T>(T model, ModelReaderWriterOptions options)
        {
            var builder = new StringBuilder();
            using (var writer = XmlWriter.Create(builder, new XmlWriterSettings { OmitXmlDeclaration = true }))
            {
                writer.WriteObjectValue(model, options, typeof(T).Name);
            }
            return builder.ToString();
        }

        private static XmlAdvancedModel CreateXmlAdvancedModel()
            => BasicTypeSpecModelFactory.XmlAdvancedModel(
                name: "root",
                id: "id",
                originalName: "original",
                xmlIdentifier: "identifier",
                content: "content",
                label: "label",
                data: BinaryData.FromString("data"),
                nestedModel: BasicTypeSpecModelFactory.XmlNestedModel("nested", 7),
                anotherModel: BasicTypeSpecModelFactory.XmlNestedModel("another", 8));

        // An XmlAdvancedModel with a value for every property, including each shape of nested model.
        private static XmlAdvancedModel CreateNestedXmlAdvancedModel()
            => BasicTypeSpecModelFactory.XmlAdvancedModel(
                name: "root",
                age: 30,
                enabled: true,
                score: 1.5f,
                optionalString: "optional",
                optionalInt: 5,
                nullableString: "nullable",
                id: "id",
                version: 2,
                isActive: true,
                originalName: "original",
                xmlIdentifier: "identifier",
                content: "content",
                unwrappedStrings: ["a", "b"],
                unwrappedCounts: [1, 2],
                unwrappedItems: [CreateXmlItem("unwrapped1", 1), CreateXmlItem("unwrapped2", 2)],
                wrappedColors: ["red", "blue"],
                items: [CreateXmlItem("wrapped", 3)],
                nestedModel: BasicTypeSpecModelFactory.XmlNestedModel("nested", 7),
                optionalNestedModel: BasicTypeSpecModelFactory.XmlNestedModel("optionalNested", 9),
                metadata: new Dictionary<string, string> { ["key"] = "value" },
                createdOn: new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.Zero),
                duration: TimeSpan.FromMinutes(5),
                data: BinaryData.FromString("data"),
                fixedEnum: StringFixedEnum.Two,
                extensibleEnum: StringExtensibleEnum.Four,
                optionalFixedEnum: IntFixedEnum.Four,
                optionalExtensibleEnum: IntExtensibleEnum.Two,
                label: "label",
                daysUsed: 4,
                fooItems: ["foo"],
                anotherModel: BasicTypeSpecModelFactory.XmlNestedModel("another", 8),
                modelsWithNamespaces: [new XmlModelWithNamespace("wrappedNamespaced")],
                unwrappedModelsWithNamespaces: [new XmlModelWithNamespace("unwrappedNamespaced")],
                listOfListFoo: [new List<XmlItem> { CreateXmlItem("listOfList", 4) }],
                dictionaryFoo: new Dictionary<string, XmlItem> { ["entry"] = CreateXmlItem("dictionary", 5) },
                dictionaryOfDictionaryFoo: new Dictionary<string, IDictionary<string, XmlItem>>
                {
                    ["outer"] = new Dictionary<string, XmlItem> { ["inner"] = CreateXmlItem("dictionaryOfDictionary", 6) }
                },
                dictionaryListFoo: new Dictionary<string, IList<XmlItem>> { ["list"] = new List<XmlItem> { CreateXmlItem("dictionaryList", 7) } },
                listOfDictionaryFoo: [new Dictionary<string, XmlItem> { ["entry"] = CreateXmlItem("listOfDictionary", 8) }]);

        private static XmlItem CreateXmlItem(string name, int value) => BasicTypeSpecModelFactory.XmlItem(name, value, $"id-{name}");

        private static string Describe(XmlItem item) => $"{item.ItemId}/{item.ItemName}/{item.ItemValue}";

        private static string Describe(XmlNestedModel model) => $"{model.NestedId}/{model.Value}";

        // The XML that CreateNestedXmlAdvancedModel serializes to.
        private const string NestedXmlAdvancedModelXml = """
            <AdvancedXmlModel id="id" version="2" isActive="true" xml-id="identifier" ns1:label="label" xmlns:ns1="https://example.com/ns1"><name>root</name><age>30</age><enabled>true</enabled><score>1.5</score><optionalString>optional</optionalString><optionalInt>5</optionalInt><nullableString>nullable</nullableString><RenamedProperty>original</RenamedProperty><unwrappedStrings>a</unwrappedStrings><unwrappedStrings>b</unwrappedStrings><unwrappedCounts>1</unwrappedCounts><unwrappedCounts>2</unwrappedCounts><unwrappedItems itemId="id-unwrapped1"><itemName>unwrapped1</itemName><itemValue>1</itemValue></unwrappedItems><unwrappedItems itemId="id-unwrapped2"><itemName>unwrapped2</itemName><itemValue>2</itemValue></unwrappedItems><wrappedColors><string>red</string><string>blue</string></wrappedColors><ItemCollection><Item itemId="id-wrapped"><itemName>wrapped</itemName><itemValue>3</itemValue></Item></ItemCollection><nestedModel nestedId="7"><value>nested</value></nestedModel><optionalNestedModel nestedId="9"><value>optionalNested</value></optionalNestedModel><metadata><key>value</key></metadata><createdAt>2024-01-02T03:04:05.0000000Z</createdAt><duration>PT5M</duration><data>ZGF0YQ==</data><fixedEnum>2</fixedEnum><extensibleEnum>4</extensibleEnum><optionalFixedEnum>4</optionalFixedEnum><optionalExtensibleEnum>2</optionalExtensibleEnum><ns2:daysUsed xmlns:ns2="https://example.com/ns2">4</ns2:daysUsed><foo:fooItems xmlns:foo="http://www.contoso.com/anotherbook.dtd"><string>foo</string></foo:fooItems><bar:anotherModel nestedId="8" xmlns:bar="http://www.contoso.com/anothermodel.dtd"><value>another</value></bar:anotherModel><modelsWithNamespaces><ns1:XmlModelWithNamespace xmlns:ns1="http://www.example.com/namespace"><foo>wrappedNamespaced</foo></ns1:XmlModelWithNamespace></modelsWithNamespaces><unwrappedModelsWithNamespaces><foo>unwrappedNamespaced</foo></unwrappedModelsWithNamespaces><listOfListFoo><Array><XmlItem itemId="id-listOfList"><itemName>listOfList</itemName><itemValue>4</itemValue></XmlItem></Array></listOfListFoo><dictionaryFoo><entry itemId="id-dictionary"><itemName>dictionary</itemName><itemValue>5</itemValue></entry></dictionaryFoo><dictionaryOfDictionaryFoo><outer><inner itemId="id-dictionaryOfDictionary"><itemName>dictionaryOfDictionary</itemName><itemValue>6</itemValue></inner></outer></dictionaryOfDictionaryFoo><dictionaryListFoo><list><XmlItem itemId="id-dictionaryList"><itemName>dictionaryList</itemName><itemValue>7</itemValue></XmlItem></list></dictionaryListFoo><listOfDictionaryFoo><Record><entry itemId="id-listOfDictionary"><itemName>listOfDictionary</itemName><itemValue>8</itemValue></entry></Record></listOfDictionaryFoo>content</AdvancedXmlModel>
            """;

        private static async IAsyncEnumerable<T> ToAsyncEnumerable<T>(params T[] items)
        {
            foreach (var item in items)
            {
                await Task.Yield();
                yield return item;
            }
        }

        private sealed class StreamingItemProxy : TestProxy<StreamingItem>
        {
            protected override StreamingItem Transform(StreamingItem model)
            {
                model.Message = $"proxy:{model.Message}";
                return model;
            }

            protected override string? Describe(StreamingItem model) => model.Message;
        }

        // Implements only the JSON members and declines XML payloads and XML writes.
        private sealed class JsonOnlyTreeProxy : PersistableModelProxy<Tree>
        {
            public override bool CanHandle(Tree model, ModelReaderWriterOptions options) => options.Format != "X";

            public override bool CanHandle(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options)
                => options.Format != "X" && base.CanHandle(data, options);

            public override Tree Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                var tree = ReadModel<Tree>(BinaryData.FromString(document.RootElement.GetRawText()), ModelReaderWriterOptions.Json);
                tree.Id = $"json:{tree.Id}";
                return tree;
            }

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                var tree = GetProxiedModel<Tree>(options);
                writer.WriteStartObject();
                writer.WriteString("species", "tree");
                writer.WriteString("id", $"json:{tree.Id}");
                writer.WriteNumber("height", tree.Height);
                writer.WriteNumber("age", tree.Age);
                writer.WriteEndObject();
            }
        }

        // Passes reads through by reentering ModelReaderWriter with the options it received, which System.ClientModel rejects.
        private sealed class ReentrantTreeProxy : PersistableModelProxy<Tree>
        {
            public override Tree Create(BinaryData data, ModelReaderWriterOptions options) => ReadModel<Tree>(data, options);

            public override Tree Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => throw new NotSupportedException();

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => throw new NotSupportedException();
        }

        // Maps the service's "nextPage" property to the page model's next link, as a library adapting another service's
        // page shape would.
        private sealed class ThingPageProxy : PersistableModelProxy<ThingPage>
        {
            public override ThingPage Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                var buffer = new ArrayBufferWriter<byte>();
                using (var writer = new Utf8JsonWriter(buffer))
                {
                    writer.WriteStartObject();
                    foreach (var property in document.RootElement.EnumerateObject())
                    {
                        writer.WritePropertyName(property.NameEquals("nextPage") ? "next" : property.Name);
                        property.Value.WriteTo(writer);
                    }
                    writer.WriteEndObject();
                }
                return ReadModel<ThingPage>(new BinaryData(buffer.WrittenMemory), ModelReaderWriterOptions.Json);
            }

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => throw new NotSupportedException();
        }

        private sealed class ThingProxy : TestProxy<ThingModel>
        {
            public ThingProxy(bool canHandle = true) : base(canHandle)
            {
            }

            protected override ThingModel Transform(ThingModel model)
            {
                model.Name = $"proxy:{model.Name}";
                return model;
            }

            protected override string? Describe(ThingModel model) => model.Name;
        }

        // Implements only the abstract JSON members, as System.ClientModel recommends for JSON proxies.
        private sealed class JsonOnlyThingProxy : PersistableModelProxy<ThingModel>
        {
            public override ThingModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                var thing = ReadModel<ThingModel>(BinaryData.FromString(document.RootElement.GetRawText()), ModelReaderWriterOptions.Json);
                thing.Name = $"json:{thing.Name}";
                return thing;
            }

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("json", GetProxiedModel<ThingModel>(options).Name);
                writer.WriteEndObject();
            }
        }

        private sealed class XmlNestedModelProxy : XmlTestProxy<XmlNestedModel>
        {
            protected override XmlNestedModel Transform(XmlNestedModel model)
            {
                model.Value = $"proxy:{model.Value}";
                return model;
            }

            protected override string DescribeXml(XmlNestedModel model)
                => $"""<XmlNestedModel nestedId="{model.NestedId}"><value>proxied:{model.Value}</value></XmlNestedModel>""";
        }

        private sealed class XmlItemProxy : XmlTestProxy<XmlItem>
        {
            protected override XmlItem Transform(XmlItem model)
            {
                model.ItemName = $"proxy:{model.ItemName}";
                return model;
            }
        }

        private sealed class XmlAdvancedModelProxy : XmlTestProxy<XmlAdvancedModel>
        {
            protected override XmlAdvancedModel Transform(XmlAdvancedModel model)
            {
                model.Name = $"proxy:{model.Name}";
                return model;
            }

            protected override string DescribeXml(XmlAdvancedModel model)
                => $"""<AdvancedXmlModel><name>proxied:{model.Name}</name></AdvancedXmlModel>""";
        }

        // Writes the nested model as an empty element, which only carries its attribute.
        private sealed class EmptyXmlNestedModelProxy : XmlTestProxy<XmlNestedModel>
        {
            protected override XmlNestedModel Transform(XmlNestedModel model) => model;

            protected override string DescribeXml(XmlNestedModel model) => $"""<XmlNestedModel nestedId="{model.NestedId}" />""";
        }

        // XML proxies override the non-JSON members; reads transform the model's own XML deserialization and writes
        // emit XML describing the original model.
        private abstract class XmlTestProxy<T> : PersistableModelProxy<T> where T : class
        {
            public int ReadCount { get; private set; }

            public int WriteCount { get; private set; }

            protected abstract T Transform(T model);

            protected virtual string DescribeXml(T model) => throw new NotSupportedException();

            public override T Create(BinaryData data, ModelReaderWriterOptions options)
            {
                ReadCount++;
                return Transform(ReadModel<T>(data, ModelReaderWriterOptions.Xml));
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
            {
                WriteCount++;
                return BinaryData.FromString(DescribeXml(GetProxiedModel<T>(options)));
            }

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "X";

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => throw new NotSupportedException();

            public override T Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => throw new NotSupportedException();
        }

        // Tree supports JSON and XML, so its proxy reads and writes whichever format the operation requests and records it.
        private sealed class TreeProxy : PersistableModelProxy<Tree>
        {
            public int ReadCount { get; private set; }

            public int WriteCount { get; private set; }

            public string? LastReadFormat { get; private set; }

            public string? LastWriteFormat { get; private set; }

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

            public override Tree Create(BinaryData data, ModelReaderWriterOptions options)
            {
                if (options.Format != "X")
                {
                    return base.Create(data, options);
                }
                ReadCount++;
                LastReadFormat = "X";
                return Transform(ReadModel<Tree>(data, ModelReaderWriterOptions.Xml));
            }

            public override Tree Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                ReadCount++;
                LastReadFormat = "J";
                using var document = JsonDocument.ParseValue(ref reader);
                return Transform(ReadModel<Tree>(BinaryData.FromString(document.RootElement.GetRawText()), ModelReaderWriterOptions.Json));
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
            {
                if (options.Format != "X")
                {
                    return base.Write(options);
                }
                WriteCount++;
                LastWriteFormat = "X";
                var tree = GetProxiedModel<Tree>(options);
                return BinaryData.FromString($"<Tree><species>tree</species><id>proxied:{tree.Id}</id><height>{tree.Height}</height><age>{tree.Age}</age></Tree>");
            }

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                WriteCount++;
                LastWriteFormat = "J";
                var tree = GetProxiedModel<Tree>(options);
                writer.WriteStartObject();
                writer.WriteString("species", "tree");
                writer.WriteString("id", $"proxied:{tree.Id}");
                writer.WriteNumber("height", tree.Height);
                writer.WriteNumber("age", tree.Age);
                writer.WriteEndObject();
            }

            private static Tree Transform(Tree tree)
            {
                tree.Id = $"proxy:{tree.Id}";
                return tree;
            }
        }

        // Handles animals and every type derived from them; it can decline dogs so they keep their own serialization.
        private sealed class AnimalProxy : TestProxy<Animal>
        {
            private readonly bool _handlesDogs;

            public AnimalProxy(bool handlesDogs = true)
            {
                _handlesDogs = handlesDogs;
            }

            public override bool CanHandle(Animal model, ModelReaderWriterOptions options) => _handlesDogs || model is not Dog;

            public override bool CanHandle(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options)
            {
                using var document = JsonDocument.Parse(data);
                return _handlesDogs || document.RootElement.GetProperty("kind").GetString() != "dog";
            }

            public override bool CanHandle(Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                return _handlesDogs || document.RootElement.GetProperty("kind").GetString() != "dog";
            }

            protected override Animal Transform(Animal model)
            {
                model.Name = $"proxy:{model.Name}";
                return model;
            }

            protected override string? Describe(Animal model) => model.Name;
        }

        private sealed class DogProxy : TestProxy<Dog>
        {
            protected override Dog Transform(Dog model)
            {
                model.Name = $"proxy:{model.Name}";
                return model;
            }

            protected override string? Describe(Dog model) => model.Name;
        }

        // Reads by delegating to the model's own serialization and transforming the result, and writes a marker
        // object describing the original model so tests can tell which serializer handled each nested model.
        private abstract class TestProxy<T> : PersistableModelProxy<T> where T : class
        {
            private readonly bool _canHandle;

            protected TestProxy(bool canHandle = true)
            {
                _canHandle = canHandle;
            }

            public int ReadCount { get; private set; }

            public int WriteCount { get; private set; }

            protected abstract T Transform(T model);

            protected abstract string? Describe(T model);

            public override bool CanHandle(T model, ModelReaderWriterOptions options) => _canHandle;

            public override bool CanHandle(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options) => _canHandle;

            public override bool CanHandle(Utf8JsonReader reader, ModelReaderWriterOptions options) => _canHandle;

            public override T Create(BinaryData data, ModelReaderWriterOptions options)
            {
                ReadCount++;
                return Transform(ReadModel<T>(data, ModelReaderWriterOptions.Json));
            }

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                WriteCount++;
                writer.WriteStartObject();
                writer.WriteString("proxied", Describe(GetProxiedModel<T>(options)));
                writer.WriteEndObject();
            }

            public override T Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                return Create(BinaryData.FromString(document.RootElement.GetRawText()), options);
            }
        }
    }
}
