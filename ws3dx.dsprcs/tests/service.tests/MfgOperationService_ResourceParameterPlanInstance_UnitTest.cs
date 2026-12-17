//------------------------------------------------------------------------------------------------------------------------------------
// Copyright 2022 Dassault Systèmes - CPE EMED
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
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using ws3dx.core.exception;
using ws3dx.dsprcs.data;
using ws3dx.dsprcs.data.impl;
using ws3dx.dsprcs.service;
using ws3dx.shared.data;

namespace NUnitTestProject
{
    public class MfgOperationService_ResourceParameterPlanInstance_UnitTests : MfgOperationServiceTestsSetup
    {
        [TestCase("", 0, 0)]
        public async Task GetResourceParameterPlanInstances(string mfgOperationId, int top, int skip)
        {
            MfgOperationService mfgOperationService = ServiceFactoryCreate(await Authenticate());

            IEnumerable<IResourceParamPlanInstanceMask> ret = await mfgOperationService.GetResourceParameterPlanInstances(mfgOperationId, top, skip);

            Assert.IsNotNull(ret);
        }

        [TestCase("", "")]
        public async Task GetResourceParameterPlanInstance(string mfgOperationId, string resourceParameterPlanInstanceId)
        {
            MfgOperationService mfgOperationService = ServiceFactoryCreate(await Authenticate());

            IResourceParamPlanInstanceMask ret = await mfgOperationService.GetResourceParameterPlanInstance<IResourceParamPlanInstanceMask>(mfgOperationId, resourceParameterPlanInstanceId);

            Assert.IsNotNull(ret);
        }

        [TestCase("")]
        public async Task AddResourceParameterPlanInstance(string mfgOperationId)
        {
            MfgOperationService mfgOperationService = ServiceFactoryCreate(await Authenticate());

            ICreateResourceParameterPlanInstancesRefObject request = new CreateResourceParameterPlanInstancesRefObject();

            try
            {
                IEnumerable<IResourceParamPlanInstanceMask> ret = await mfgOperationService.AddResourceParameterPlanInstance<IResourceParamPlanInstanceMask>(mfgOperationId, request);

                Assert.IsNotNull(ret);
            }
            catch (HttpResponseException _ex)
            {
                string errorMessage = await _ex.GetErrorMessage();
                Assert.Fail(errorMessage);
            }
        }

        [TestCase("", "")]
        public async Task RemoveResourceParameterPlanInstance(string mfgOperationId, string resourceParameterPlanInstanceId)
        {
            MfgOperationService mfgOperationService = ServiceFactoryCreate(await Authenticate());


            try
            {
                IGenericResponse ret = await mfgOperationService.RemoveResourceParameterPlanInstance(mfgOperationId, resourceParameterPlanInstanceId);

                Assert.IsNotNull(ret);
            }
            catch (HttpResponseException _ex)
            {
                string errorMessage = await _ex.GetErrorMessage();
                Assert.Fail(errorMessage);
            }
        }
    }
}