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

using System.Threading.Tasks;
using ws3dx.authentication.data;
using ws3dx.core.data.impl;
using ws3dx.dseng.core.service;
using ws3dx.dseng.tests.service.tests;

namespace NUnitTestProject
{
   public class EngItemServiceTestsSetup : PassportAuthenticationTestSetup
   {
      public async Task<EngItemService> GetAuthenticatedEngineeringServiceAsync()
      {
         return ServiceFactoryCreate(await Authenticate());
      }

      public virtual EngItemService ServiceFactoryCreate(IPassportAuthentication _passport)
      {
         return new EngItemService(GetServiceUrl(), _passport)
         {
            Tenant = GetTenant(),
            SecurityContext = GetDefaultSecurityContext()
         };
      }

      public EngItemService GatewayServiceFactoryCreate()
      {
         APIGatewayTestConfiguration gateway = GetAPIGatewayConfiguration();

         return new EngItemService(gateway.ServiceUrl, gateway.Passport, gateway.EndpointResolver)
         {
            Tenant = GetTenant(),
            SecurityContext = gateway.SecurityContext
         };
      }

        public virtual EngItemService ServiceFactoryCreate(IPassportAuthentication _passport, string _role, string _organizationName, string _collabSpace)
        {
            return new EngItemService(GetServiceUrl(), _passport)
            {
                Tenant = GetTenant(),
                SecurityContext =  string.Format("{0}.{1}.{2}", _role, _organizationName, _collabSpace)
        };
    }
    }
}