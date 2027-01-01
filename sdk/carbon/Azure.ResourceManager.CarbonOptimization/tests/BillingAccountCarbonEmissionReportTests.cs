// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.CarbonOptimization.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.CarbonOptimization.Tests
{
    public class BillingAccountCarbonEmissionReportTests
    {
        private static readonly ResourceIdentifier BillingAccountScope =
            new ResourceIdentifier("/providers/Microsoft.Billing/billingAccounts/12345678-1234-1234-1234-123456789012");

        private static readonly CarbonEmissionQueryDateRange SampleDateRange =
            new CarbonEmissionQueryDateRange(
                new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero));

        private const string SampleOverallSummaryResponseJson =
            "{\"value\":[{\"dataType\":\"OverallSummaryData\",\"latestMonthEmissions\":12.5,\"previousMonthEmissions\":10.0,\"monthOverMonthEmissionsChangeRatio\":0.25,\"monthlyEmissionsChangeValue\":2.5}],\"skipToken\":\"next-page-token\"}";

        [TestCase(true)]
        [TestCase(false)]
        public async Task QueryCarbonEmissionReportsByBillingAccountSendsExpectedRequestAndDeserializesResponse(bool isAsync)
        {
            RequestMethod? capturedMethod = null;
            string capturedPath = null;
            string capturedQuery = null;
            string capturedBody = null;

            MockTransport mockTransport = new MockTransport(request =>
            {
                capturedMethod = request.Method;
                capturedPath = request.Uri.Path;
                capturedQuery = request.Uri.Query;
                if (request.Content != null)
                {
                    using MemoryStream stream = new MemoryStream();
                    request.Content.WriteTo(stream, CancellationToken.None);
                    capturedBody = Encoding.UTF8.GetString(stream.ToArray());
                }

                MockResponse mockResponse = new MockResponse(200);
                mockResponse.SetContent(SampleOverallSummaryResponseJson);
                return mockResponse;
            });

            ArmClient client = new ArmClient(
                new MockCredential(),
                Guid.Empty.ToString(),
                new ArmClientOptions { Transport = mockTransport });

            BillingAccountItemDetailsReportQueryFilter filter = new BillingAccountItemDetailsReportQueryFilter(
                SampleDateRange,
                new[] { CarbonEmissionScope.Scope1, CarbonEmissionScope.Scope3 },
                BillingAccountCarbonEmissionCategoryType.Subscription,
                100)
            {
                OrderBy = BillingAccountCarbonEmissionQueryOrderByColumn.LatestMonthEmissions,
                SortDirection = CarbonEmissionQuerySortDirection.Desc,
                SkipToken = "cursor-1"
            };
            filter.SubscriptionList.Add("00000000-0000-0000-0000-000000000001");
            filter.ResourceTypeList.Add(new ResourceType("microsoft.storage/storageaccounts"));
            filter.LocationList.Add("east us");
            filter.LocationList.Add("west us 2");
            filter.LocationList.Add("north europe");

            Response<CarbonEmissionListResult> response = isAsync
                ? await client.QueryCarbonEmissionReportsByBillingAccountAsync(BillingAccountScope, filter).ConfigureAwait(false)
                : client.QueryCarbonEmissionReportsByBillingAccount(BillingAccountScope, filter);

            Assert.AreEqual(RequestMethod.Post, capturedMethod);
            Assert.AreEqual(
                "/providers/Microsoft.Billing/billingAccounts/12345678-1234-1234-1234-123456789012/providers/Microsoft.Carbon/carbonEmissionReports",
                capturedPath);
            Assert.AreEqual("?api-version=2026-05-01-preview", capturedQuery);

            Assert.IsNotNull(capturedBody);
            using (JsonDocument requestDoc = JsonDocument.Parse(capturedBody))
            {
                JsonElement root = requestDoc.RootElement;
                Assert.AreEqual("ItemDetailsReport", root.GetProperty("reportType").GetString());
                Assert.AreEqual("2025-03-01", root.GetProperty("dateRange").GetProperty("start").GetString());
                Assert.AreEqual("2025-03-01", root.GetProperty("dateRange").GetProperty("end").GetString());
                Assert.AreEqual("Subscription", root.GetProperty("categoryType").GetString());
                Assert.AreEqual(100, root.GetProperty("pageSize").GetInt32());
                Assert.AreEqual("LatestMonthEmissions", root.GetProperty("orderBy").GetString());
                Assert.AreEqual("Desc", root.GetProperty("sortDirection").GetString());
                Assert.AreEqual("cursor-1", root.GetProperty("skipToken").GetString());
                Assert.AreEqual("00000000-0000-0000-0000-000000000001", root.GetProperty("subscriptionList")[0].GetString());
                Assert.AreEqual("microsoft.storage/storageaccounts", root.GetProperty("resourceTypeList")[0].GetString());
                Assert.AreEqual("east us", root.GetProperty("locationList")[0].GetString());
                Assert.AreEqual("west us 2", root.GetProperty("locationList")[1].GetString());
                Assert.AreEqual("north europe", root.GetProperty("locationList")[2].GetString());
                Assert.AreEqual("Scope1", root.GetProperty("carbonScopeList")[0].GetString());
                Assert.AreEqual("Scope3", root.GetProperty("carbonScopeList")[1].GetString());
            }

            Assert.IsNotNull(response.Value);
            Assert.AreEqual("next-page-token", response.Value.SkipToken);
            Assert.AreEqual(1, response.Value.Value.Count);
            CarbonEmissionOverallSummary summary = response.Value.Value[0] as CarbonEmissionOverallSummary;
            Assert.IsNotNull(summary);
            Assert.AreEqual(CarbonEmissionDataType.OverallSummaryData, summary.DataType);
            Assert.AreEqual(12.5, summary.LatestMonthEmissions);
            Assert.AreEqual(10.0, summary.PreviousMonthEmissions);
        }

        [Test]
        public void QueryCarbonEmissionReportsByBillingAccountValidatesArguments()
        {
            ArmClient client = new ArmClient(
                new MockCredential(),
                Guid.Empty.ToString(),
                new ArmClientOptions { Transport = new MockTransport(_ => new MockResponse(200)) });

            BillingAccountCarbonEmissionQueryFilter filter = new BillingAccountOverallSummaryReportQueryFilter(
                SampleDateRange,
                new[] { CarbonEmissionScope.Scope1 });

            Assert.Throws<ArgumentNullException>(() =>
                CarbonOptimizationExtensions.QueryCarbonEmissionReportsByBillingAccount(null, BillingAccountScope, filter));
            Assert.ThrowsAsync<ArgumentNullException>(async () =>
                await CarbonOptimizationExtensions.QueryCarbonEmissionReportsByBillingAccountAsync(null, BillingAccountScope, filter).ConfigureAwait(false));
            Assert.Throws<ArgumentNullException>(() =>
                client.QueryCarbonEmissionReportsByBillingAccount(null, filter));
            Assert.ThrowsAsync<ArgumentNullException>(async () =>
                await client.QueryCarbonEmissionReportsByBillingAccountAsync(null, filter).ConfigureAwait(false));
            Assert.Throws<ArgumentNullException>(() =>
                client.QueryCarbonEmissionReportsByBillingAccount(BillingAccountScope, null));
            Assert.ThrowsAsync<ArgumentNullException>(async () =>
                await client.QueryCarbonEmissionReportsByBillingAccountAsync(BillingAccountScope, null).ConfigureAwait(false));
        }

        [TestCase("east us")]
        [TestCase("west us 2")]
        [TestCase("north europe")]
        public void BillingAccountOverallSummaryReportQueryFilterRoundTripsPolymorphically(string location)
        {
            BillingAccountOverallSummaryReportQueryFilter filter = new BillingAccountOverallSummaryReportQueryFilter(
                SampleDateRange,
                new[] { CarbonEmissionScope.Scope1, CarbonEmissionScope.Scope2 });
            filter.SubscriptionList.Add("11111111-1111-1111-1111-111111111111");
            filter.ResourceTypeList.Add(new ResourceType("microsoft.compute/virtualmachines"));
            filter.LocationList.Add(location);

            BinaryData serialized = ModelReaderWriter.Write(
                filter,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerCarbonOptimizationContext.Default);

            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.AreEqual("OverallSummaryReport", doc.RootElement.GetProperty("reportType").GetString());
                Assert.AreEqual("microsoft.compute/virtualmachines", doc.RootElement.GetProperty("resourceTypeList")[0].GetString());
                Assert.AreEqual(location, doc.RootElement.GetProperty("locationList")[0].GetString());
            }

            BillingAccountCarbonEmissionQueryFilter deserialized =
                ModelReaderWriter.Read<BillingAccountCarbonEmissionQueryFilter>(
                    serialized,
                    ModelReaderWriterOptions.Json,
                    AzureResourceManagerCarbonOptimizationContext.Default);

            BillingAccountOverallSummaryReportQueryFilter typed = deserialized as BillingAccountOverallSummaryReportQueryFilter;
            Assert.IsNotNull(typed);
            Assert.AreEqual(SampleDateRange.StartOn, typed.DateRange.StartOn);
            Assert.AreEqual(1, typed.SubscriptionList.Count);
            Assert.AreEqual("11111111-1111-1111-1111-111111111111", typed.SubscriptionList[0]);
            Assert.AreEqual(new ResourceType("microsoft.compute/virtualmachines"), typed.ResourceTypeList[0]);
            Assert.AreEqual(location, typed.LocationList[0]);
            Assert.AreEqual(2, typed.CarbonScopeList.Count);
        }

        [Test]
        public void BillingAccountMonthlySummaryReportQueryFilterRoundTripsPolymorphically()
        {
            BillingAccountMonthlySummaryReportQueryFilter filter = new BillingAccountMonthlySummaryReportQueryFilter(
                new CarbonEmissionQueryDateRange(
                    new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero)),
                new[] { CarbonEmissionScope.Scope2 });

            BinaryData serialized = ModelReaderWriter.Write(
                filter,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerCarbonOptimizationContext.Default);

            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.AreEqual("MonthlySummaryReport", doc.RootElement.GetProperty("reportType").GetString());
                Assert.AreEqual("2025-01-01", doc.RootElement.GetProperty("dateRange").GetProperty("start").GetString());
                Assert.AreEqual("2025-03-01", doc.RootElement.GetProperty("dateRange").GetProperty("end").GetString());
            }

            BillingAccountCarbonEmissionQueryFilter deserialized =
                ModelReaderWriter.Read<BillingAccountCarbonEmissionQueryFilter>(
                    serialized,
                    ModelReaderWriterOptions.Json,
                    AzureResourceManagerCarbonOptimizationContext.Default);

            Assert.IsInstanceOf<BillingAccountMonthlySummaryReportQueryFilter>(deserialized);
            Assert.AreEqual(1, deserialized.CarbonScopeList.Count);
            Assert.AreEqual(CarbonEmissionScope.Scope2, deserialized.CarbonScopeList[0]);
        }

        [Test]
        public void BillingAccountItemDetailsReportQueryFilterRoundTripsPolymorphically()
        {
            BillingAccountItemDetailsReportQueryFilter filter = new BillingAccountItemDetailsReportQueryFilter(
                SampleDateRange,
                new[] { CarbonEmissionScope.Scope1 },
                BillingAccountCarbonEmissionCategoryType.Location,
                250)
            {
                OrderBy = BillingAccountCarbonEmissionQueryOrderByColumn.MonthlyEmissionsChangeValue,
                SortDirection = CarbonEmissionQuerySortDirection.Asc,
                SkipToken = "page-2"
            };

            BinaryData serialized = ModelReaderWriter.Write(
                filter,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerCarbonOptimizationContext.Default);

            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.AreEqual("ItemDetailsReport", doc.RootElement.GetProperty("reportType").GetString());
                Assert.AreEqual("Location", doc.RootElement.GetProperty("categoryType").GetString());
                Assert.AreEqual(250, doc.RootElement.GetProperty("pageSize").GetInt32());
                Assert.AreEqual("MonthlyEmissionsChangeValue", doc.RootElement.GetProperty("orderBy").GetString());
                Assert.AreEqual("Asc", doc.RootElement.GetProperty("sortDirection").GetString());
                Assert.AreEqual("page-2", doc.RootElement.GetProperty("skipToken").GetString());
            }

            BillingAccountCarbonEmissionQueryFilter deserialized =
                ModelReaderWriter.Read<BillingAccountCarbonEmissionQueryFilter>(
                    serialized,
                    ModelReaderWriterOptions.Json,
                    AzureResourceManagerCarbonOptimizationContext.Default);

            BillingAccountItemDetailsReportQueryFilter typed = deserialized as BillingAccountItemDetailsReportQueryFilter;
            Assert.IsNotNull(typed);
            Assert.AreEqual(BillingAccountCarbonEmissionCategoryType.Location, typed.CategoryType);
            Assert.AreEqual(250, typed.PageSize);
            Assert.AreEqual(BillingAccountCarbonEmissionQueryOrderByColumn.MonthlyEmissionsChangeValue, typed.OrderBy);
            Assert.AreEqual(CarbonEmissionQuerySortDirection.Asc, typed.SortDirection);
            Assert.AreEqual("page-2", typed.SkipToken);
        }

        [Test]
        public void BillingAccountTopItemsSummaryReportQueryFilterRoundTripsPolymorphically()
        {
            BillingAccountTopItemsSummaryReportQueryFilter filter = new BillingAccountTopItemsSummaryReportQueryFilter(
                SampleDateRange,
                new[] { CarbonEmissionScope.Scope3 },
                BillingAccountCarbonEmissionCategoryType.ResourceType,
                5);

            BinaryData serialized = ModelReaderWriter.Write(
                filter,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerCarbonOptimizationContext.Default);

            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.AreEqual("TopItemsSummaryReport", doc.RootElement.GetProperty("reportType").GetString());
                Assert.AreEqual("ResourceType", doc.RootElement.GetProperty("categoryType").GetString());
                Assert.AreEqual(5, doc.RootElement.GetProperty("topItems").GetInt32());
            }

            BillingAccountCarbonEmissionQueryFilter deserialized =
                ModelReaderWriter.Read<BillingAccountCarbonEmissionQueryFilter>(
                    serialized,
                    ModelReaderWriterOptions.Json,
                    AzureResourceManagerCarbonOptimizationContext.Default);

            BillingAccountTopItemsSummaryReportQueryFilter typed = deserialized as BillingAccountTopItemsSummaryReportQueryFilter;
            Assert.IsNotNull(typed);
            Assert.AreEqual(BillingAccountCarbonEmissionCategoryType.ResourceType, typed.CategoryType);
            Assert.AreEqual(5, typed.TopItems);
        }

        [Test]
        public void BillingAccountTopItemsMonthlySummaryReportQueryFilterRoundTripsPolymorphically()
        {
            BillingAccountTopItemsMonthlySummaryReportQueryFilter filter = new BillingAccountTopItemsMonthlySummaryReportQueryFilter(
                new CarbonEmissionQueryDateRange(
                    new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero)),
                new[] { CarbonEmissionScope.Scope1, CarbonEmissionScope.Scope2, CarbonEmissionScope.Scope3 },
                BillingAccountCarbonEmissionCategoryType.Subscription,
                10);

            BinaryData serialized = ModelReaderWriter.Write(
                filter,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerCarbonOptimizationContext.Default);

            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.AreEqual("TopItemsMonthlySummaryReport", doc.RootElement.GetProperty("reportType").GetString());
                Assert.AreEqual("Subscription", doc.RootElement.GetProperty("categoryType").GetString());
                Assert.AreEqual(10, doc.RootElement.GetProperty("topItems").GetInt32());
            }

            BillingAccountCarbonEmissionQueryFilter deserialized =
                ModelReaderWriter.Read<BillingAccountCarbonEmissionQueryFilter>(
                    serialized,
                    ModelReaderWriterOptions.Json,
                    AzureResourceManagerCarbonOptimizationContext.Default);

            BillingAccountTopItemsMonthlySummaryReportQueryFilter typed = deserialized as BillingAccountTopItemsMonthlySummaryReportQueryFilter;
            Assert.IsNotNull(typed);
            Assert.AreEqual(BillingAccountCarbonEmissionCategoryType.Subscription, typed.CategoryType);
            Assert.AreEqual(10, typed.TopItems);
        }

        [Test]
        public void BillingAccountCarbonEmissionQueryFilterDeserializesUnknownDiscriminator()
        {
            BinaryData json = BinaryData.FromString(
                "{\"reportType\":\"FutureReportType\",\"dateRange\":{\"start\":\"2025-03-01\",\"end\":\"2025-03-01\"},\"resourceTypeList\":[\"microsoft.storage/storageaccounts\"],\"locationList\":[\"east us\"],\"carbonScopeList\":[\"Scope1\"]}");

            BillingAccountCarbonEmissionQueryFilter deserialized =
                ModelReaderWriter.Read<BillingAccountCarbonEmissionQueryFilter>(
                    json,
                    ModelReaderWriterOptions.Json,
                    AzureResourceManagerCarbonOptimizationContext.Default);

            Assert.IsNotNull(deserialized);
            Assert.AreEqual(new ResourceType("microsoft.storage/storageaccounts"), deserialized.ResourceTypeList[0]);
            Assert.AreEqual("east us", deserialized.LocationList[0]);
            Assert.AreEqual(CarbonEmissionScope.Scope1, deserialized.CarbonScopeList[0]);
        }
    }
}
