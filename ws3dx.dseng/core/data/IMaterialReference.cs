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
// Summary: Defines a unified material reference associated as core or covering material.
//------------------------------------------------------------------------------------------------------------------------------------

using ws3dx.dseng.data.impl;
using ws3dx.serialization.attribute;

namespace ws3dx.dseng.data
{
   /// <summary>
   /// Describes a unified material associated with an Engineering Item as core or covering material.
   /// </summary>
   [ConcreteInterfaceImpConverter(typeof(MaterialReference))]
   public interface IMaterialReference
   {
      /// <summary>
      /// Gets or sets whether the unified material is applied as core or covering material.
      /// </summary>
      public string AppliedAs { get; set; }

      /// <summary>
      /// Gets or sets the unified material identifier.
      /// </summary>
      public string Identifier { get; set; }

      /// <summary>
      /// Gets or sets the source URL for the unified material.
      /// </summary>
      public string Source { get; set; }

      /// <summary>
      /// Gets or sets the resource type for the unified material.
      /// </summary>
      public string Type { get; set; }

      /// <summary>
      /// Gets or sets the relative resource path for the unified material.
      /// </summary>
      public string RelativePath { get; set; }
   }
}
