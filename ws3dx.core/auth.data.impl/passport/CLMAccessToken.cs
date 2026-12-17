using System;

namespace ws3dx.authentication.data.impl.passport
{
   public sealed class CLMAccessToken
   {
      internal CLMAccessToken(string accessToken, string tokenType, DateTimeOffset expiresAtUtc, DateTimeOffset refreshAtUtc)
      {
         AccessToken = accessToken;
         TokenType = tokenType;
         ExpiresAtUtc = expiresAtUtc;
         RefreshAtUtc = refreshAtUtc;
      }

      public string AccessToken { get; }
      public string TokenType { get; }
      public DateTimeOffset ExpiresAtUtc { get; }
      internal DateTimeOffset RefreshAtUtc { get; }
   }
}
