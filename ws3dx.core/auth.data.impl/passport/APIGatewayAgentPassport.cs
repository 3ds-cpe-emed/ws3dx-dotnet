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
using System.Net;
using System.Net.Http;
using ws3dx.authentication.data;

namespace ws3dx.authentication.data.impl.passport
{
   public class APIGatewayAgentPassport : IPassportAuthentication
   {
      private readonly AgentPassport m_agentPassport;
      private readonly string m_apiKey;

      public APIGatewayAgentPassport(string agentId, string agentSecret, string apiKey)
      {
         if (string.IsNullOrWhiteSpace(apiKey))
         {
            throw new ArgumentException("An API key is required.", nameof(apiKey));
         }

         m_agentPassport = new AgentPassport(agentId, agentSecret, true);
         m_apiKey = apiKey;
      }

      public bool AuthenticateRequest(HttpRequestMessage request, bool refreshAutomatically = true)
      {
         // there is no need to refresh the token automatically for Agent authentication.          
         bool isAuthenticated = m_agentPassport.AuthenticateRequest(request, false);
         APIGatewayHeaders.SetApiKey(request, m_apiKey);
         return isAuthenticated;
      }

      public bool IsCookieAuthentication()
      {
         return m_agentPassport.IsCookieAuthentication();
      }

      public CookieContainer GetCookieContainer()
      {
         return m_agentPassport.GetCookieContainer();
      }

      public string GetIdentity()
      {
         return m_agentPassport.GetIdentity();
      }

      public bool IsValid()
      {
         return m_agentPassport.IsValid();
      }
   }
}
