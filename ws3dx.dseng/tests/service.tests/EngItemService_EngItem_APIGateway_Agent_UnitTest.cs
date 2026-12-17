using System.Threading.Tasks;
using NUnit.Framework;
using ws3dx.authentication.data;
using ws3dx.dseng.core.service;

namespace NUnitTestProject
{
   [Category("API Gateway")]
   [Category("Openness Agent Authentication")]
   public class EngItemService_EngItem_APIGateway_Agent_UnitTests : EngItemService_EngItem_UnitTests
   {
      public override Task<IPassportAuthentication> Authenticate()
      {
         return Task.FromResult(GetAPIGatewayConfiguration().Passport);
      }

      public override EngItemService ServiceFactoryCreate(IPassportAuthentication _passport)
      {
         return GatewayServiceFactoryCreate();
      }

      public override EngItemService ServiceFactoryCreate(IPassportAuthentication _passport, string _role, string _organizationName, string _collabSpace)
      {
         APIGatewayTestConfiguration gateway = GetAPIGatewayConfiguration();
         return new EngItemService(gateway.ServiceUrl, gateway.Passport, gateway.EndpointResolver)
         {
            Tenant = GetTenant(),
            SecurityContext = string.Format("{0}.{1}.{2}", _role, _organizationName, _collabSpace)
         };
      }
   }
}
