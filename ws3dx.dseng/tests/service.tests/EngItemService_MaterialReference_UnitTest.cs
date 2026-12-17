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
// Summary: Tests material get, attach, and detach service operations.
//------------------------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using ws3dx.authentication.data;
using ws3dx.core.exception;
using ws3dx.dseng.core.service;
using ws3dx.dseng.data;
using ws3dx.dseng.data.impl;
using ws3dx.shared.data;

namespace NUnitTestProject
{
   public class EngItemService_MaterialReference_UnitTests : EngItemServiceTestsSetup
   {
      [TestCase("EE504F02505528006AA3B03A000055E1")]
      public async Task GetMaterials(string engItemId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);

         try
         {
            IList<IMaterialReference> response = await engItemService.GetMaterials(engItemId);

            Assert.IsNotNull(response);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }

      [TestCase("EE504F02505528006AA3B03A000055E1", "")]
      public async Task AttachCoreMaterial(string engItemId, string matItemId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);

         IMaterialReference material = new CoreMaterial(matItemId, engItemService.EnoviaServiceURL);

         try
         {
            IList<IMaterialReference> response = await engItemService.AttachMaterial(engItemId, material);

            Assert.IsNotNull(response);
            Assert.Greater(response.Count, 0);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }

      [TestCase("EE504F02505528006AA3B03A000055E1", "")]
      public async Task AttachCoveringMaterial(string engItemId, string matItemId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);

         IMaterialReference material = new CoveringMaterial(matItemId, engItemService.EnoviaServiceURL);

         try
         {
            IList<IMaterialReference> response = await engItemService.AttachMaterial(engItemId, material);

            Assert.IsNotNull(response);
            Assert.Greater(response.Count, 0);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }

      [TestCase("EE504F02505528006AA3B03A000055E1", "")]
      public async Task DetachCoreMaterial(string engItemId, string matItemId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);

         IMaterialReference material = new CoreMaterial(matItemId, engItemService.EnoviaServiceURL);

         try
         {
            IGenericResponse response = await engItemService.DetachMaterial(engItemId, material);

            Assert.IsNotNull(response);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }

      [TestCase("EE504F02505528006AA3B03A000055E1", "")]
      public async Task DetachCoveringMaterial(string engItemId, string matItemId)
      {
         IPassportAuthentication passport = await Authenticate();
         EngItemService engItemService = ServiceFactoryCreate(passport);

         IMaterialReference material = new CoveringMaterial(matItemId, engItemService.EnoviaServiceURL);

         try
         {
            IGenericResponse response = await engItemService.DetachMaterial(engItemId, material);

            Assert.IsNotNull(response);
         }
         catch (HttpResponseException ex)
         {
            string errorMessage = await ex.GetErrorMessage();
            Assert.Fail(errorMessage);
         }
      }
   }
}