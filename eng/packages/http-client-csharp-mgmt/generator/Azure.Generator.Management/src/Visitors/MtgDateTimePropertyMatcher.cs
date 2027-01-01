// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Utilities;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Providers;
using System;
using System.Collections.Generic;

namespace Azure.Generator.Management.Visitors;

internal sealed class MtgDateTimePropertyMatcher
{
    private readonly Dictionary<PropertyProvider, InputProperty> _sourceProperties = new(ReferenceEqualityComparer.Instance);

    private static readonly HashSet<string> _mtgDateTimeVerbPrefixes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Change",
        "Creation",
        "Deletion",
        "End",
        "Expiration",
        "Expire",
        "Modification",
        "Start",
    };

    private static readonly string[] _mtgDateTimeSuffixes =
    [
        "Timestamp",
        "DateTime",
        "Time",
        "Date",
        "On",
        "At",
    ];

    private static readonly Dictionary<string, string> _mpgDateTimeNounToVerb = new(StringComparer.Ordinal)
    {
        ["Creation"] = "Created",
        ["Deletion"] = "Deleted",
        ["Expiration"] = "Expire",
        ["Modification"] = "Modified",
    };

    internal void RegisterSourceProperty(PropertyProvider propertyProvider, InputProperty inputProperty)
    {
        _sourceProperties[propertyProvider] = inputProperty;
    }

    internal void RegisterDerivedProperty(PropertyProvider propertyProvider, PropertyProvider sourceProperty)
    {
        if (_sourceProperties.TryGetValue(sourceProperty, out var inputProperty))
        {
            _sourceProperties[propertyProvider] = inputProperty;
        }
    }

    internal IReadOnlyList<string> GetHistoricalPropertyNames(PropertyProvider property)
    {
        var candidates = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal) { property.Name };
        CollectHistoricalPropertyNames(property, candidates, seen);
        return candidates;
    }

    internal IReadOnlyList<string> GetHistoricalCombinedPropertyNames(
        PropertyProvider innerProperty,
        PropertyProvider parentProperty)
    {
        var currentCombined = PropertyHelpers.GetCombinedPropertyName(innerProperty, parentProperty);
        var candidates = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal) { currentCombined };

        var parentCandidates = GetParentCandidateNames(parentProperty);
        var innerCandidates = GetHistoricalPropertyNames(innerProperty);

        foreach (var parentName in parentCandidates)
        {
            if (parentName is not null)
            {
                AddCandidate(PropertyHelpers.GetCombinedPropertyName(innerProperty, parentProperty, parentPropertyName: parentName), candidates, seen);
            }

            foreach (var innerName in innerCandidates)
            {
                AddCandidate(PropertyHelpers.GetCombinedPropertyName(innerProperty, parentProperty, innerName, parentName), candidates, seen);
            }
        }

        return candidates;
    }

    private void CollectHistoricalPropertyNames(PropertyProvider property, List<string> candidates, HashSet<string> seen)
    {
        if (TryGetPreviousMpgDateTimePropertyName(property, out var previousDateTimeName))
        {
            AddCandidate(previousDateTimeName, candidates, seen);
        }

        if (property is FlattenedPropertyProvider { IsSafeFlattened: true } safeFlattened)
        {
            foreach (var combined in GetHistoricalCombinedPropertyNames(safeFlattened.OriginalProperty, safeFlattened.FlattenedProperty))
            {
                AddCandidate(combined, candidates, seen);
            }
        }

        if (_sourceProperties.TryGetValue(property, out var inputProperty))
        {
            var rawName = inputProperty.Name.ToIdentifierName();
            if (rawName != property.Name)
            {
                if (TryRestoreUrlTokens(property.Name, rawName, restoreTrailingUrl: false, out var restoredNonTrailing))
                {
                    AddCandidate(restoredNonTrailing, candidates, seen);
                }

                if (TryRestoreUrlTokens(property.Name, rawName, restoreTrailingUrl: true, out var restoredAll))
                {
                    AddCandidate(restoredAll, candidates, seen);
                }
            }
        }
    }

    private List<string?> GetParentCandidateNames(PropertyProvider parentProperty)
    {
        var names = new List<string?> { null };
        var seen = new HashSet<string>(StringComparer.Ordinal) { parentProperty.Name };
        foreach (var historicalParent in GetHistoricalPropertyNames(parentProperty))
        {
            if (seen.Add(historicalParent))
            {
                names.Add(historicalParent);
            }
        }

        return names;
    }

    private static void AddCandidate(string? candidate, List<string> candidates, HashSet<string> seen)
    {
        if (!string.IsNullOrEmpty(candidate) && seen.Add(candidate))
        {
            candidates.Add(candidate);
        }
    }

    private static bool TryRestoreUrlTokens(string currentName, string rawName, bool restoreTrailingUrl, out string restoredName)
    {
        restoredName = string.Empty;
        if (currentName.Length != rawName.Length || currentName.Length < 3)
        {
            return false;
        }

        char[]? buffer = null;
        for (var i = 0; i <= rawName.Length - 3; i++)
        {
            if (!restoreTrailingUrl && i == rawName.Length - 3)
            {
                continue;
            }

            var rawSlice = rawName.AsSpan(i, 3);
            if ((rawSlice.SequenceEqual("Url".AsSpan()) || rawSlice.SequenceEqual("URL".AsSpan())) &&
                currentName.AsSpan(i, 3).SequenceEqual("Uri".AsSpan()))
            {
                buffer ??= currentName.ToCharArray();
                rawSlice.CopyTo(buffer.AsSpan(i, 3));
                i += 2;
            }
        }

        if (buffer is null)
        {
            return false;
        }

        restoredName = new string(buffer);
        return true;
    }

    internal bool IsMtgRenamedDateTimeProperty(PropertyProvider? property)
    {
        if (property is null ||
            !_sourceProperties.TryGetValue(property, out var inputProperty) ||
            !IsDateTimeInputType(inputProperty.Type))
        {
            return false;
        }

        var name = inputProperty.Name;
        var suffixLength = GetMtgDateTimeSuffixLength(name);
        if (suffixLength == 0 || suffixLength == name.Length || HasExcludedMtgDateTimeComponent(name, suffixLength))
        {
            return false;
        }

        if (name.EndsWith("Timestamp", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith("TimeStamp", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var prefix = name[..^suffixLength];
        foreach (var key in _mtgDateTimeVerbPrefixes)
        {
            if (prefix.Equals(key, StringComparison.OrdinalIgnoreCase) ||
                (prefix.Length > key.Length &&
                 prefix.EndsWith(key, StringComparison.OrdinalIgnoreCase) &&
                 char.IsUpper(prefix[^key.Length])))
            {
                return true;
            }
        }

        return false;
    }

    internal bool TryGetPreviousMpgDateTimePropertyName(PropertyProvider property, out string previousName)
    {
        previousName = string.Empty;
        if (!IsMtgRenamedDateTimeProperty(property) ||
            !_sourceProperties.TryGetValue(property, out var inputProperty))
        {
            return false;
        }

        var inputName = inputProperty.Name.ToIdentifierName();
        if (inputName.EndsWith("Timestamp", StringComparison.OrdinalIgnoreCase) ||
            inputName.EndsWith("TimeStamp", StringComparison.OrdinalIgnoreCase) ||
            inputName.EndsWith("On", StringComparison.OrdinalIgnoreCase))
        {
            previousName = inputName;
            return true;
        }

        var suffixLength = GetPreviousMpgDateTimeSuffixLength(inputName);
        if (suffixLength == 0 || suffixLength == inputName.Length)
        {
            return false;
        }

        var prefix = inputName[..^suffixLength];
        previousName = $"{(_mpgDateTimeNounToVerb.TryGetValue(prefix, out var verb) ? verb : prefix)}On";
        return true;
    }

    internal bool HasSameSourceProperty(PropertyProvider expectedProperty, PropertyProvider? candidateProperty)
        => candidateProperty is not null &&
            _sourceProperties.TryGetValue(expectedProperty, out var expectedInput) &&
            _sourceProperties.TryGetValue(candidateProperty, out var candidateInput) &&
            ReferenceEquals(expectedInput, candidateInput);

    internal bool HasSameSourceProperty(PropertyProvider expectedProperty, ValueExpression candidate)
    {
        if (candidate is not VariableExpression variable ||
            !_sourceProperties.TryGetValue(expectedProperty, out var expectedInput))
        {
            return false;
        }

        foreach (var (property, inputProperty) in _sourceProperties)
        {
            if (ReferenceEquals(expectedInput, inputProperty) &&
                ReferenceEquals(property.AsVariableExpression, variable))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsDateTimeInputType(InputType inputType) => inputType switch
    {
        InputDateTimeType => true,
        InputPrimitiveType { Kind: InputPrimitiveTypeKind.PlainDate } => true,
        InputNullableType nullableType => IsDateTimeInputType(nullableType.Type),
        _ => false
    };

    private static int GetMtgDateTimeSuffixLength(string name)
    {
        foreach (var candidate in _mtgDateTimeSuffixes)
        {
            if (name.EndsWith(candidate, StringComparison.OrdinalIgnoreCase))
            {
                return candidate.Length;
            }
        }

        return 0;
    }

    private static int GetPreviousMpgDateTimeSuffixLength(string name)
    {
        if (name.Length > "DateTime".Length && name.EndsWith("DateTime", StringComparison.Ordinal))
        {
            return "DateTime".Length;
        }

        if (name.Length > "Time".Length &&
            (name.EndsWith("Time", StringComparison.Ordinal) || name.EndsWith("Date", StringComparison.Ordinal)))
        {
            return "Time".Length;
        }

        return name.Length > "At".Length && name.EndsWith("At", StringComparison.Ordinal)
            ? "At".Length
            : 0;
    }

    private static bool HasExcludedMtgDateTimeComponent(string name, int suffixLength)
    {
        var prefix = name[..^suffixLength];
        return prefix.Equals("First", StringComparison.OrdinalIgnoreCase) ||
            prefix.Equals("Last", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("From", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("To", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith("PointInTime", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("StatusTimestamp", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("StatusTimeStamp", StringComparison.OrdinalIgnoreCase);
    }
}
