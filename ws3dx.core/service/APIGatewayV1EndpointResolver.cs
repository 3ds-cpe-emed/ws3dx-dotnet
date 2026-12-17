// ------------------------------------------------------------------------------------------------------------------------------------
// Copyright 2023 Dassault Systèmes - CPE EMED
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
// ------------------------------------------------------------------------------------------------------------------------------------

using System;

namespace ws3dx.core.service
{
   public static class APIGatewayV1EndpointResolver
   {
      private const string MODELER_RESOURCE_PREFIX = "resources/v1/modeler/";
      private const string CSRF_RESOURCE_PATH = "resources/v1/application/CSRF";
      private const string API_GATEWAY_CSRF_RESOURCE_PATH = "api/3dspace-csrf/v1";

      public static string Resolve(string endpoint)
      {
         if (endpoint == null)
         {
            throw new ArgumentNullException(nameof(endpoint));
         }

         bool hasLeadingSlash = endpoint.StartsWith("/", StringComparison.Ordinal);
         string endpointPath = hasLeadingSlash ? endpoint.Substring(1) : endpoint;

         if (string.Equals(endpointPath, CSRF_RESOURCE_PATH, StringComparison.OrdinalIgnoreCase))
         {
            return hasLeadingSlash ? "/" + API_GATEWAY_CSRF_RESOURCE_PATH : API_GATEWAY_CSRF_RESOURCE_PATH ;
         }

         if (!endpointPath.StartsWith(MODELER_RESOURCE_PREFIX, StringComparison.OrdinalIgnoreCase))
         {
            return endpoint;
         }

         string modelerPath = endpointPath.Substring(MODELER_RESOURCE_PREFIX.Length);
         int moduleSeparator = modelerPath.IndexOf('/');
         string module = moduleSeparator < 0 ? modelerPath : modelerPath.Substring(0, moduleSeparator);

         if (string.IsNullOrWhiteSpace(module))
         {
            return endpoint;
         }

         string suffix = moduleSeparator < 0 ? string.Empty : modelerPath.Substring(moduleSeparator);
         string resolvedEndpoint = $"api/{module}/v1{suffix}";

         return hasLeadingSlash ? $"/{resolvedEndpoint}" : resolvedEndpoint;
      }
   }
}
