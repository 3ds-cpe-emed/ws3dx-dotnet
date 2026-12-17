// Copyright 2022-2026 Dassault Systèmes - CPE EMED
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
// SDK Compatibility History
// Updated for dseng 2027x GA; includes cumulative updates since 2025x GA.
// Summary: Models Make From response data for supported resource types and quantity dimensions.
//------------------------------------------------------------------------------------------------------------------------------------

using System.Text.Json.Serialization;
using ws3dx.shared.data;

namespace ws3dx.dseng.data.impl
{
    public class MakeFrom : IMakeFrom
   {
      [JsonPropertyName("quantity")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public IQuantity Quantity { get; set; }

      [JsonPropertyName("length")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public IQuantity Length { get; set; }

      [JsonPropertyName("width")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public IQuantity Width { get; set; }

      [JsonPropertyName("treeOrder")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string TreeOrder { get; set; }

      [JsonPropertyName("resource")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public ITypedUriIdentifier Resource { get; set; }

      [JsonPropertyName("isComputed")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public bool? IsComputed { get; set; }

      [JsonPropertyName("id")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string Id { get; set; }

      [JsonPropertyName("asRequired")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public bool? AsRequired { get; set; }

      [JsonPropertyName("cestamp")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string Cestamp { get; set; }

      [JsonPropertyName("referenceName")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string ReferenceName { get; set; }
   }
}