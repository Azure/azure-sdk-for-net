// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.AI.ContentUnderstanding.Tests
{
    /// <summary>
    /// Defensive tests for <c>OperationWithId</c> to ensure it properly delegates
    /// all virtual methods from <see cref="Operation{T}"/> to its inner operation.
    /// </summary>
    /// <remarks>
    /// <c>OperationWithId</c> uses the decorator/wrapper pattern around <c>Operation&lt;BinaryData&gt;</c>.
    /// This means it must manually delegate every virtual method. If a method is missed,
    /// the call silently falls back to the base class default instead of reaching the inner
    /// operation's override (e.g., <c>ProtocolOperation&lt;BinaryData&gt;</c>).
    ///
    /// This test uses reflection to detect any virtual methods on <see cref="Operation{T}"/> or
    /// <see cref="Operation"/> that <c>OperationWithId</c> does not override. If Azure.Core adds
    /// new virtual methods in the future, this test will fail, alerting us to add the delegation.
    ///
    /// Regression test for GitHub issue #56840 (GetRehydrationToken returned null).
    /// </remarks>
    [TestFixture]
    public class OperationWithIdDelegationTests
    {
        [Test]
        public async Task ConvertedNestedWaitDisposesIntermediateResponses(
            [Values(false, true)] bool isAsync,
            [Values(false, true)] bool responseOnly,
            [Values(0, 1, 2)] int waitMode)
        {
            using var initialResponse = new StreamDisposingResponse(202);
            initialResponse.AddHeader("Operation-Location", "https://test/operations/operation-id");
            using var firstResponse = new StreamDisposingResponse(200);
            firstResponse.SetContent("{\"status\":\"Running\"}");
            using var secondResponse = new StreamDisposingResponse(200);
            secondResponse.SetContent("{\"status\":\"Running\"}");
            using var finalResponse = new StreamDisposingResponse(200);
            finalResponse.SetContent("{\"status\":\"Succeeded\",\"value\":42}");
            using var request = new MockRequest { Method = RequestMethod.Post };
            request.Uri.Reset(new Uri("https://test/analyze"));
            var diagnostics = new ClientDiagnostics(ClientOptions.Default);
            var protocol = new ProtocolOperation<BinaryData>(diagnostics,
                new HttpPipeline(new MockTransport(firstResponse, secondResponse, finalResponse)), request, initialResponse,
                OperationFinalStateVia.OperationLocation, "Analyze", response => response.Content);
            int conversions = 0;
            var operation = ProtocolOperationHelpers.Convert<BinaryData, int>(new OperationWithId(protocol),
                response => { conversions++; return 42; }, diagnostics, "Analyze");
            var strategy = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero);
            Response response;
            if (responseOnly)
            {
                response = (isAsync, waitMode) switch
                {
                    (true, 0) => await operation.WaitForCompletionResponseAsync(),
                    (true, 1) => await operation.WaitForCompletionResponseAsync(TimeSpan.Zero),
                    (true, _) => await operation.WaitForCompletionResponseAsync(strategy),
                    (false, 0) => operation.WaitForCompletionResponse(),
                    (false, 1) => operation.WaitForCompletionResponse(TimeSpan.Zero),
                    _ => operation.WaitForCompletionResponse(strategy)
                };
            }
            else
            {
                var result = (isAsync, waitMode) switch
                {
                    (true, 0) => await operation.WaitForCompletionAsync(),
                    (true, 1) => await operation.WaitForCompletionAsync(TimeSpan.Zero, default),
                    (true, _) => await operation.WaitForCompletionAsync(strategy, default),
                    (false, 0) => operation.WaitForCompletion(),
                    (false, 1) => operation.WaitForCompletion(TimeSpan.Zero, default),
                    _ => operation.WaitForCompletion(strategy, default)
                };
                Assert.AreEqual(42, result.Value);
                response = result.GetRawResponse();
            }

            Assert.AreEqual("operation-id", operation.Id);
            Assert.AreEqual(42, operation.Value);
            Assert.AreEqual(42, operation.Value);
            Assert.AreEqual(1, conversions);
            Assert.AreEqual(1, firstResponse.DisposeCount);
            Assert.AreEqual(1, secondResponse.DisposeCount);
            Assert.AreSame(finalResponse, response);
            Assert.IsFalse(initialResponse.IsDisposed);
            Assert.IsFalse(finalResponse.IsDisposed);
            Assert.IsTrue(finalResponse.ContentStream.CanRead);
        }

        private sealed class StreamDisposingResponse : MockResponse
        {
            public int DisposeCount { get; private set; }

            public StreamDisposingResponse(int status) : base(status) { }

            public override void Dispose()
            {
                DisposeCount++;
                ContentStream?.Dispose();
                base.Dispose();
            }
        }

        // Methods that are intentionally NOT overridden in OperationWithId.
        // Each entry must have a justification comment.
        private static readonly HashSet<string> AllowedNonOverrides = new(StringComparer.Ordinal)
        {
            // Object methods — no behavioral impact for the decorator pattern.
            "Equals",
            "GetHashCode",
            "ToString",
        };

        [Test]
        public void OperationWithId_ShouldOverrideAllVirtualMethods()
        {
            // Load the OperationWithId type via reflection (it's internal)
            Type? operationWithIdType = typeof(ContentUnderstandingClient).Assembly
                .GetType("Azure.AI.ContentUnderstanding.OperationWithId");

            Assert.IsNotNull(operationWithIdType,
                "OperationWithId type should exist in the Azure.AI.ContentUnderstanding assembly");

            // Get all virtual methods from the Operation<BinaryData> and Operation base classes
            // that are candidates for delegation.
            Type operationOfBinaryData = typeof(Operation<BinaryData>);
            Type operationBase = typeof(Operation);

            var baseVirtualMethods = operationOfBinaryData
                .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Concat(operationBase.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                .Where(m => m.IsVirtual && !m.IsFinal)
                .Where(m => m.DeclaringType != typeof(object)) // Exclude System.Object methods
                .Select(m => m.Name)
                .Distinct()
                .ToList();

            // Get methods that OperationWithId explicitly overrides
            var overriddenMethods = new HashSet<string>(
                operationWithIdType!
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .Where(m => m.IsVirtual)
                    .Select(m => m.Name),
                StringComparer.Ordinal);

            // Also include properties (get_Value, get_HasValue, etc.)
            var overriddenProperties = new HashSet<string>(
                operationWithIdType
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .Select(p => p.Name),
                StringComparer.Ordinal);

            // Find virtual methods that are NOT overridden and NOT in the allowlist
            var missingOverrides = new List<string>();
            foreach (string methodName in baseVirtualMethods)
            {
                // Strip "get_" / "set_" prefix for property accessors
                string baseName = methodName.StartsWith("get_", StringComparison.Ordinal) ||
                                  methodName.StartsWith("set_", StringComparison.Ordinal)
                    ? methodName.Substring(4)
                    : methodName;

                if (AllowedNonOverrides.Contains(baseName))
                    continue;

                // Check if it's overridden as a method or as a property
                bool isOverridden = overriddenMethods.Contains(methodName)
                    || overriddenProperties.Contains(baseName);

                if (!isOverridden)
                {
                    missingOverrides.Add(methodName);
                }
            }

            Assert.IsEmpty(missingOverrides,
                $"OperationWithId is missing overrides for the following virtual methods from " +
                $"Operation<BinaryData>/Operation. These must be delegated to _internalOperation " +
                $"to avoid falling back to the base class default (which may return incorrect values). " +
                $"If a method intentionally should NOT be overridden, add it to the AllowedNonOverrides " +
                $"set with a justification comment.\n\n" +
                $"Missing overrides:\n  - {string.Join("\n  - ", missingOverrides)}");
        }
    }
}
