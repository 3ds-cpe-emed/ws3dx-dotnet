using System;
using System.Net.Http;

namespace ws3dx.authentication.data.impl.passport
{
   internal static class APIGatewayHeaders
   {
      public static void SetApiKey(HttpRequestMessage request, string apiKey)
      {
         if (request == null) throw new ArgumentNullException(nameof(request));
         request.Headers.Remove("APIkey");
         request.Headers.Add("APIkey", apiKey);
      }
   }
}
