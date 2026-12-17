// ------------------------------------------------------------------------------------------------------------------------------------
// Copyright 2026 Dassault Systèmes - CPE EMED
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
using System.Net.Http.Headers;
using ws3dx.authentication.data;

namespace ws3dx.authentication.data.impl.passport
{
   public sealed class APIGatewayBearerPassport : IPassportAuthentication
   {
      private readonly CLMTokenProvider m_tokenProvider;

      public APIGatewayBearerPassport(CLMTokenProvider tokenProvider)
      {
         m_tokenProvider = tokenProvider ?? throw new ArgumentNullException(nameof(tokenProvider));
      }

      public bool AuthenticateRequest(HttpRequestMessage request, bool refreshAutomatically = true)
      {
         if (request == null) throw new ArgumentNullException(nameof(request));

         CLMAccessToken token = m_tokenProvider.GetAccessTokenDetails();
         request.Headers.Authorization = new AuthenticationHeaderValue(token.TokenType, token.AccessToken);
         APIGatewayHeaders.SetApiKey(request, m_tokenProvider.ApiKey);
         return true;
      }

      public bool IsCookieAuthentication()
      {
         return false;
      }

      public CookieContainer GetCookieContainer()
      {
         throw new NotSupportedException("Bearer authentication does not use cookies.");
      }

      public string GetIdentity()
      {
         return m_tokenProvider.ClientId;
      }

      public bool IsValid()
      {
         return m_tokenProvider.IsTokenValid;
      }
   }
}
