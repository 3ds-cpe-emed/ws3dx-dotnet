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
// Summary: Models a KPI metric request or response.
//------------------------------------------------------------------------------------------------------------------------------------

using System.Text.Json.Serialization;

namespace ws3dx.dseng.data.impl
{
   public class KpiMetric : IKpiMetric
   {
      [JsonPropertyName("MetricName")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string MetricName { get; set; }

      [JsonPropertyName("MetricKind")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string MetricKind { get; set; }

      [JsonPropertyName("Value")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string Value { get; set; }

      [JsonPropertyName("Unit")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string Unit { get; set; }

      [JsonPropertyName("Confidence")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string Confidence { get; set; }

      [JsonPropertyName("Description")]
      [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
      public string Description { get; set; }
   }
}
