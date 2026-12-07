// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using System.Collections.Generic;
using System.Linq;

namespace Azure.Generator.Management.Visitors
{
    /// <summary>
    /// This visitor will visit all properties in model types and add WirePathAttribute to all their properties with wire path info.
    /// </summary>
    internal class WirePathVisitor : ScmLibraryVisitor
    {
        private CSharpType WirePathAttributeType => ManagementClientGenerator.Instance.OutputLibrary.WirePathAttributeDefinition.Type;

        // A projection's source attributes describe the leaf, not its complete path.
        // Keep unrelated attributes and let this visitor attach the composed WirePath.
        internal static IReadOnlyList<AttributeStatement> FilterAttributesForFlatten(IReadOnlyList<AttributeStatement> attributes)
        {
            if (attributes is null || attributes.Count == 0)
            {
                return attributes ?? [];
            }
            var wirePathType = ManagementClientGenerator.Instance.OutputLibrary.WirePathAttributeDefinition.Type;
            return [.. attributes.Where(a => !IsWirePathAttribute(a, wirePathType))];
        }

        internal static bool IsWirePathAttribute(AttributeStatement attribute, CSharpType wirePathType)
        {
            // Unresolved source attributes can throw while binding their type.
            CSharpType? type;
            try
            {
                type = attribute.Type;
            }
            catch
            {
                return false;
            }
            return type is not null && (type.Equals(wirePathType)
                || type.Name == wirePathType.Name || type.Name == "WirePath");
        }

        protected override PropertyProvider? VisitProperty(PropertyProvider property)
        {
            if (property.EnclosingType is not ModelProvider || // we only add wire path in models
                property.WireInfo is null && property is not Microsoft.TypeSpec.Generator.Providers.FlattenedPropertyProvider) // upstream projections carry wire identity in Path
            {
                return base.VisitProperty(property);
            }

            // add WirePathAttribute
            // first get out its previous attributes
            var attributes = property is Microsoft.TypeSpec.Generator.Providers.FlattenedPropertyProvider
                ? FilterAttributesForFlatten(property.Attributes)
                : property.Attributes;
            // skip if a WirePathAttribute has already been added (the same PropertyProvider
            // instance may be visited more than once when shared across models, e.g. via hierarchyBuilding)
            var wirePathType = WirePathAttributeType;
            if (attributes.Any(a => IsWirePathAttribute(a, wirePathType)))
            {
                return base.VisitProperty(property);
            }
            // get the wire path
            var wirePath = GetWirePath(property);
            // add WirePathAttribute to the list
            var wirePathAttribute = new AttributeStatement(wirePathType,
                [
                    new LiteralExpression(wirePath),
                ]);
            property.Update(attributes: [.. attributes, wirePathAttribute]);

            return base.VisitProperty(property);
        }

        private static string GetWirePath(PropertyProvider property)
        {
            if (property is Microsoft.TypeSpec.Generator.Providers.FlattenedPropertyProvider upstream)
            {
                return string.Join('.', upstream.Path.Select(p => p.WireInfo!.SerializedName));
            }
            return property.WireInfo!.SerializedName;
        }
    }
}
