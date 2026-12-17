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
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ws3dx.authentication.data.impl.passport
{
   public sealed class CLMTokenProvider : IDisposable
   {
      private const string TOKEN_ENDPOINT_PATH = "/clm/oauth2/token";
      private static readonly TimeSpan TOKEN_REFRESH_SKEW = TimeSpan.FromMinutes(1);

      private readonly object m_syncRoot = new object();
      private readonly HttpClient m_httpClient;
      private readonly bool m_ownsHttpClient;
      private readonly Uri m_tokenEndpoint;
      private readonly string m_clientId;
      private readonly string m_clientSecret;
      private readonly Func<DateTimeOffset> m_utcNow;

      private CLMAccessToken m_cachedToken;

      public CLMTokenProvider(string clmServiceUrl, string clientId, string clientSecret, string apiKey)
         : this(clmServiceUrl, clientId, clientSecret, apiKey, new HttpClient(), true, () => DateTimeOffset.UtcNow)
      {
      }

      public CLMTokenProvider(string clmServiceUrl, string clientId, string clientSecret, string apiKey, HttpClient httpClient)
         : this(clmServiceUrl, clientId, clientSecret, apiKey, httpClient, false, () => DateTimeOffset.UtcNow)
      {
      }

      public CLMTokenProvider(string clmServiceUrl, string clientId, string clientSecret, string apiKey, HttpClient httpClient, Func<DateTimeOffset> utcNow)
         : this(clmServiceUrl, clientId, clientSecret, apiKey, httpClient, false, utcNow)
      {
      }

      internal CLMTokenProvider(string clmServiceUrl, string clientId, string clientSecret, string apiKey, HttpClient httpClient, bool ownsHttpClient, Func<DateTimeOffset> utcNow)
      {
         if (string.IsNullOrWhiteSpace(clmServiceUrl)) throw new ArgumentException("A CLM service URL is required.", nameof(clmServiceUrl));
         if (string.IsNullOrWhiteSpace(clientId)) throw new ArgumentException("A client ID is required.", nameof(clientId));
         if (clientSecret == null) throw new ArgumentNullException(nameof(clientSecret));
         if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("An API key is required.", nameof(apiKey));
         if (httpClient == null) throw new ArgumentNullException(nameof(httpClient));
         if (utcNow == null) throw new ArgumentNullException(nameof(utcNow));

         UriBuilder tokenEndpoint = new UriBuilder(clmServiceUrl);
         tokenEndpoint.Path = tokenEndpoint.Path.TrimEnd('/') + TOKEN_ENDPOINT_PATH;
         tokenEndpoint.Query = string.Empty;
         tokenEndpoint.Fragment = string.Empty;
         m_tokenEndpoint = tokenEndpoint.Uri;
         if (!string.Equals(m_tokenEndpoint.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
         {
            throw new ArgumentException("The CLM service URL must use HTTPS.", nameof(clmServiceUrl));
         }

         m_clientId = clientId;
         m_httpClient = httpClient;
         ApiKey = apiKey;
         m_ownsHttpClient = ownsHttpClient;
         m_utcNow = utcNow;
         m_clientSecret = clientSecret;
      }

      public string GetAccessToken()
      {
         return GetAccessTokenDetails().AccessToken;
      }

      public CLMAccessToken GetAccessTokenDetails()
      {
         lock (m_syncRoot)
         {
            DateTimeOffset now = m_utcNow();
            if (m_cachedToken != null && now < m_cachedToken.RefreshAtUtc)
            {
               return m_cachedToken;
            }

            m_cachedToken = RequestToken();
            return m_cachedToken;
         }
      }

      public string ClientId { get { return m_clientId; } }
      public string ApiKey { get; }
      public bool IsTokenValid
      {
         get
         {
            lock (m_syncRoot)
            {
               return m_cachedToken != null && m_utcNow() < m_cachedToken.ExpiresAtUtc;
            }
         }
      }

      private CLMAccessToken RequestToken()
      {
         string query = "client_id=" + Uri.EscapeDataString(m_clientId)
            + "&client_secret=" + Uri.EscapeDataString(Base64UrlEncoder.Encode(m_clientSecret))
            + "&grant_type=client_credentials";
         Uri requestUri = new UriBuilder(m_tokenEndpoint) { Query = query }.Uri;

         using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri))
         {
            request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            using (HttpResponseMessage response = m_httpClient.SendAsync(request).GetAwaiter().GetResult())
            {
               response.EnsureSuccessStatusCode();
               using (JsonDocument document = JsonDocument.Parse(response.Content.ReadAsStringAsync().GetAwaiter().GetResult()))
               {
                  JsonElement root = document.RootElement;
                  string accessToken = root.GetProperty("access_token").GetString();
                  string tokenType = root.GetProperty("token_type").GetString();
                  int expiresInSeconds = root.GetProperty("expires_in").GetInt32();

                  if (string.IsNullOrWhiteSpace(accessToken))
                  {
                     throw new InvalidOperationException("The token endpoint returned an empty access token.");
                  }
                  if (string.IsNullOrWhiteSpace(tokenType))
                  {
                     throw new InvalidOperationException("The token endpoint returned an empty token type.");
                  }
                  if (expiresInSeconds <= 0)
                  {
                     throw new InvalidOperationException("The token endpoint returned an invalid expires_in value.");
                  }

                  DateTimeOffset issuedAt = m_utcNow();
                  DateTimeOffset expiresAt = issuedAt.AddSeconds(expiresInSeconds);
                  DateTimeOffset refreshAt = expiresAt - TOKEN_REFRESH_SKEW;
                  if (refreshAt <= issuedAt)
                  {
                     refreshAt = expiresAt;
                  }

                  return new CLMAccessToken(accessToken, tokenType, expiresAt, refreshAt);
               }
            }
         }
      }

      public void Dispose()
      {
         if (m_ownsHttpClient)
         {
            m_httpClient.Dispose();
         }
      }
   }
}
