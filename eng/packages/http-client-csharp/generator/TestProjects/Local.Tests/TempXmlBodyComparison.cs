// Temporary verification; deleted after the run.
using System;
using System.ClientModel.Primitives;
using System.IO;
using System.Text;
using Azure.Core;
using BasicTypeSpec;
using NUnit.Framework;

namespace TestProjects.Local.Tests
{
    public class TempXmlBodyComparison
    {
        [Test]
        public void CompareXmlRequestBodies()
        {
            var xmlOnly = BasicTypeSpecModelFactory.XmlAdvancedModel(
                name: "root", id: "id", originalName: "original", xmlIdentifier: "identifier", content: "content", label: "label",
                data: BinaryData.FromString("data"),
                nestedModel: BasicTypeSpecModelFactory.XmlNestedModel("nested", 7),
                anotherModel: BasicTypeSpecModelFactory.XmlNestedModel("another", 8));

            // Previous XML-only body: the implicit operator, rewritten to XmlWriterContent by XmlSerializableVisitor.
            RequestContent before = xmlOnly;
            var after = xmlOnly.ToRequestContent(ModelSerializationExtensions.WireOptions);
            Report("XmlAdvancedModel", before, after);

            // Previous dual-format XML body: ToRequestContent("X") -> XmlWriterContent + WriteObjectValue(this, options, "Tree").
            var tree = new Tree("request", 10, 5);
            var oldTree = new XmlWriterContent();
            oldTree.XmlWriter.WriteObjectValue(tree, new ModelReaderWriterOptions("X"), "Tree");
            var newTree = tree.ToRequestContent(ModelSerializationExtensions.WireOptions.ToXmlOptions());
            Report("Tree", oldTree, newTree);
        }

        private static void Report(string name, RequestContent before, RequestContent after)
        {
            var b = Read(before);
            var a = Read(after);
            TestContext.Out.WriteLine($"{name}: identical={b == a}");
            TestContext.Out.WriteLine($"  before: {b}");
            TestContext.Out.WriteLine($"  after : {a}");
        }

        private static string Read(RequestContent content)
        {
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            var bytes = stream.ToArray();
            var bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            return (bom ? "[BOM]" : "") + Encoding.UTF8.GetString(bytes, bom ? 3 : 0, bytes.Length - (bom ? 3 : 0));
        }
    }
}
