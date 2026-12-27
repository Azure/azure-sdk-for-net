// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Linq;
using System.Text.Json;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using NUnit.Framework;

namespace Azure.Search.Documents.Tests
{
    public partial class SimpleFieldPermissionTests
    {
        [TestCase("userIds")]
        [TestCase("groupIds")]
        [TestCase("rbacScope")]
        public void SimpleFieldSetsPermissionFilter(string permissionFilter)
        {
            SearchField field = new SimpleField("myField", SearchFieldDataType.String)
            {
                PermissionFilter = permissionFilter
            };

            Assert.AreEqual(new PermissionFilter(permissionFilter), field.PermissionFilter);
        }

        [TestCase("userIds")]
        [TestCase("groupIds")]
        [TestCase("rbacScope")]
        public void SimpleFieldAttributeSetsPermissionFilter(string permissionFilter)
        {
            var attribute = new SimpleFieldAttribute { PermissionFilter = permissionFilter };
            SearchField field = new SearchField("myField", SearchFieldDataType.String);
            ((ISearchFieldAttribute)attribute).SetField(field);

            Assert.AreEqual(new PermissionFilter(permissionFilter), field.PermissionFilter);
        }

        [Test]
        public void SimpleFieldAttributeDoesNotSetPermissionFilterWhenNull()
        {
            SearchField field = new SearchField("myField", SearchFieldDataType.String)
            {
                PermissionFilter = PermissionFilter.RbacScope
            };

            ((ISearchFieldAttribute)new SimpleFieldAttribute()).SetField(field);

            Assert.AreEqual(PermissionFilter.RbacScope, field.PermissionFilter);
        }

        [Test]
        public void SimpleFieldDefaultsPermissionFilterToNull()
        {
            SearchField field = new SimpleField("myField", SearchFieldDataType.String);

            Assert.IsNull(field.PermissionFilter);
        }

        [TestCase("userIds")]
        [TestCase("groupIds")]
        [TestCase("rbacScope")]
        public void SearchableFieldSetsPermissionFilter(string permissionFilter)
        {
            SearchField field = new SearchableField("myField") { PermissionFilter = permissionFilter };

            Assert.AreEqual(new PermissionFilter(permissionFilter), field.PermissionFilter);
            Assert.IsTrue(field.IsSearchable);
        }

        [TestCase("userIds")]
        [TestCase("groupIds")]
        [TestCase("rbacScope")]
        public void SearchableFieldAttributeInheritsPermissionFilter(string permissionFilter)
        {
            SearchField field = new SearchField("myField", SearchFieldDataType.String);
            ((ISearchFieldAttribute)new SearchableFieldAttribute { PermissionFilter = permissionFilter }).SetField(field);

            Assert.AreEqual(new PermissionFilter(permissionFilter), field.PermissionFilter);
            Assert.IsTrue(field.IsSearchable);
        }

        [Test]
        public void FieldBuilderCopiesPermissionFilter()
        {
            SearchField field = new FieldBuilder().Build(typeof(PermissionFilteredDocument)).Single();

            Assert.AreEqual(PermissionFilter.GroupIds, field.PermissionFilter);
        }

        [Test]
        public void SimpleFieldWithoutPermissionFilterDoesNotSerializeIt()
        {
            SearchField simple = new SimpleField("simple", SearchFieldDataType.String);
            SearchField searchable = new SearchableField("searchable");

            Assert.IsFalse(Serialize(simple).TryGetProperty("permissionFilter", out _));
            Assert.IsFalse(Serialize(searchable).TryGetProperty("permissionFilter", out _));
        }

        [Test]
        public void SimpleFieldWithPermissionFilterSerializesIt()
        {
            SearchField field = new SimpleField("myField", SearchFieldDataType.String)
            {
                PermissionFilter = PermissionFilter.UserIds
            };

            Assert.AreEqual("userIds", Serialize(field).GetProperty("permissionFilter").GetString());
        }

        [Test]
        public void FieldBuilderDoesNotSerializePermissionFilterWhenNotSet()
        {
            var fields = new FieldBuilder().Build(typeof(MixedPermissionDocument)).ToDictionary(field => field.Name);

            Assert.IsFalse(Serialize(fields["Id"]).TryGetProperty("permissionFilter", out _));
            Assert.IsFalse(Serialize(fields["Title"]).TryGetProperty("permissionFilter", out _));
            Assert.AreEqual("groupIds", Serialize(fields["GroupIds"]).GetProperty("permissionFilter").GetString());
        }

        private static JsonElement Serialize(SearchField field)
        {
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(field, new ModelReaderWriterOptions("W")));
            return document.RootElement.Clone();
        }

        private class PermissionFilteredDocument
        {
            [SimpleField(PermissionFilter = "groupIds")]
            public string GroupIds { get; set; }
        }

        private class MixedPermissionDocument
        {
            [SimpleField(IsKey = true)]
            public string Id { get; set; }

            [SearchableField]
            public string Title { get; set; }

            [SimpleField(PermissionFilter = "groupIds")]
            public string GroupIds { get; set; }
        }
    }
}
