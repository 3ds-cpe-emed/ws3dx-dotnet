//------------------------------------------------------------------------------------------------------------------------------------
// Copyright 2022 Dassault Systèmes - CPE EMED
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
// Summary: Describes Make From connections for raw materials, formulated products, and physical products.
//------------------------------------------------------------------------------------------------------------------------------------

using ws3dx.dseng.data.impl;
using ws3dx.serialization.attribute;
using ws3dx.shared.data;
namespace ws3dx.dseng.data
{
   [ConcreteInterfaceImpConverter(typeof(MakeFrom))]
   public interface IMakeFrom
   {
      /// <summary>
      /// Gets the quantity details when they are returned for the associated resource. Physical Product connections do
      /// not include quantity details.
      /// </summary>
      public IQuantity Quantity { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Tree order Example: 0.0
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string TreeOrder { get; set; }

      /// <summary>
      /// Gets the associated Raw Material, Formulated Product, or Physical Product resource. Inspect its type to
      /// distinguish the resource kind.
      /// </summary>
      public ITypedUriIdentifier Resource { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Whether the value is computed Example: false
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public bool? IsComputed { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Unique id Example: BB5C825.........
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string Id { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// As required flag Example: false
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public bool? AsRequired { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Connection cestamp Example: BB5C8256A86......
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string Cestamp { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Reference name Example: Reference Description
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string ReferenceName { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Length measurement for a Raw Material with the Rectangular Area dimension. The value includes its unit of
      /// measure, dimension, and value; for example, ANGSTROM, Rectangular_Area, and 20.0.
      /// 
      /// </summary>
      ///----------------------------------------------------------------
      public IQuantity Length { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      /// 
      /// Width measurement for a Raw Material with the Rectangular Area dimension. The value includes its unit of
      /// measure, dimension, and value; for example, ANGSTROM, Rectangular_Area, and 20.0.
      /// 
      /// </summary>
      ///----------------------------------------------------------------
      public IQuantity Width { get; set; }
   }
}