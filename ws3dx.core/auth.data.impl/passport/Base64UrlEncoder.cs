using System;
using System.Text;

namespace ws3dx.authentication.data.impl.passport
{
   internal static class Base64UrlEncoder
   {
      public static string Encode(string value)
      {
         if (value == null)
         {
            throw new ArgumentNullException(nameof(value));
         }

         return Convert.ToBase64String(Encoding.UTF8.GetBytes(value))
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
      }
   }
}
