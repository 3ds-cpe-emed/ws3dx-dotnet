// Copyright 2022-2026 Dassault Systèmes - CPE EMED
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation
// files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify,
// merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished
// to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES
// OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS
// BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//------------------------------------------------------------------------------------------------------------------------------------
// SDK Compatibility History
// Updated for 3DEXPERIENCE dseng 2026x FD04 compatibility; includes cumulative updates since 2025x GA.
// Summary: Tests KPI metrics create, update, and delete service operations.
//------------------------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using ws3dx.authentication.data;
using ws3dx.core.exception;
using ws3dx.dseng.core.service;
using ws3dx.dseng.data;
using ws3dx.dseng.data.impl;
using ws3dx.shared.data.impl;

namespace NUnitTestProject
{
   public class EngItemService_Metrics_UnitTests : EngItemServiceTestsSetup
   {
      [TestCase("123", "456")]
      public async Task CreateMetrics(string engItemId, string cockpitId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);
         IKpiMetricsRequest request = CreateMetricsRequest(engItemService, cockpitId, "23", "EUR", "Sample Description");

         try
         {
            IKpiMetricsCreateResponse response = await engItemService.CreateMetrics(engItemId, request);

            Assert.IsNotNull(response);
            Assert.GreaterOrEqual(response.TotalMetricsCreated, 0);
            Assert.GreaterOrEqual(response.TotalMetricFailedToCreate, 0);
            Assert.IsNotNull(response.MetricsCreated);
            Assert.IsNotNull(response.MetricsFailed);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }

      [TestCase("123", "456")]
      public async Task UpdateMetrics(string engItemId, string cockpitId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);
         IKpiMetricsRequest request = CreateMetricsRequest(engItemService, cockpitId, "24", "INR", "Updated Description");

         try
         {
            IKpiMetricsUpdateResponse response = await engItemService.UpdateMetrics(engItemId, request);

            Assert.IsNotNull(response);
            Assert.GreaterOrEqual(response.TotalMetricsUpdated, 0);
            Assert.GreaterOrEqual(response.TotalMetricFailedToUpdate, 0);
            Assert.IsNotNull(response.MetricsUpdated);
            Assert.IsNotNull(response.MetricsFailed);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }

      [TestCase("123", "456")]
      public async Task DeleteMetrics(string engItemId, string cockpitId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);
         IKpiMetricsRequest request = CreateMetricsRequest(engItemService,cockpitId, null, null, null);

         try
         {
            IKpiMetricsDeleteResponse response = await engItemService.DeleteMetrics(engItemId, request);

            Assert.IsNotNull(response);
            Assert.GreaterOrEqual(response.TotalMetricsDeleted, 0);
            Assert.GreaterOrEqual(response.TotalMetricFailedToDelete, 0);
            Assert.IsNotNull(response.MetricsUpdated);
            Assert.IsNotNull(response.MetricsFailed);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }

      private static IKpiMetricsRequest CreateMetricsRequest(EngItemService engItemService, string cockpitId, string value, string unit, string description)
      {
         return new KpiMetricsRequest
         {
            CockpitResource = new CockpitResource(cockpitId, engItemService.EnoviaServiceURL),
            MetricResources = new List<IKpiMetric>
            {
               new KpiMetric
               {
                  MetricName = "ProcessCost",
                  MetricKind = "Estimated",
                  Value = value,
                  Unit = unit,
                  Confidence = "67",
                  Description = description
               }
            }
         };
      }
   }
}
